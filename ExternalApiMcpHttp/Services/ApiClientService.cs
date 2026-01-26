using ExternalApiMcpHttp.Models;
using System.Net.Http.Json;
using System.Text.Json;
using System.Xml.Linq;

namespace ExternalApiMcpHttp.Services;

public class ApiClientService(HttpClient httpClient)
{
    private readonly HttpClient _httpClient = httpClient;

    public (double lat, double lon) GetCoordinatesForLocation(string location)
    {
        return location.ToLower() switch
        {
            "oslo" => (59.9139, 10.7522),
            "trondheim" => (63.4305, 10.3951),
            "bergen" => (60.3913, 5.3221),
            "stavanger" => (58.9690, 5.7331),
            "kristiansand" => (58.1467, 7.9956),
            "fredrikstad" => (59.2181, 10.9298),
            "tromsø" => (69.6492, 18.9553),
            "bodø" => (67.2804, 14.4049),
            _ => (59.9139, 10.7522) // Default to Oslo
        };
    }

    public async Task<(double lat, double lon, string displayName)?> ResolveLocationAsync(string locationQuery)
    {
        try
        {
            // Use OpenStreetMap Nominatim API for global geocoding
            var response = await _httpClient.GetStringAsync(
                $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(locationQuery)}&format=json&limit=1");

            // Parse JSON response
            using var jsonDoc = JsonDocument.Parse(response);
            var results = jsonDoc.RootElement.EnumerateArray();

            if (results.Any())
            {
                var place = results.First();
                var lat = double.Parse(place.GetProperty("lat").GetString() ?? "0");
                var lon = double.Parse(place.GetProperty("lon").GetString() ?? "0");
                var name = place.GetProperty("display_name").GetString()?.Split(',')[0] ?? locationQuery;

                return (lat, lon, name);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Location search error: {ex.Message}");
        }

        return null; // Location not found
    }

    public async Task<WeatherData?> GetWeatherAsync(double lat, double lon, string locationName = "")
    {
        try
        {
            // MET Norway API returns JSON (GeoJSON format)
            var response = await _httpClient.GetStringAsync($"https://api.met.no/weatherapi/locationforecast/2.0/compact?lat={lat}&lon={lon}");

            // Parse JSON response
            using var jsonDoc = JsonDocument.Parse(response);
            var root = jsonDoc.RootElement;

            if (root.TryGetProperty("properties", out var properties) &&
                properties.TryGetProperty("timeseries", out var timeseries) &&
                timeseries.GetArrayLength() > 0)
            {
                var firstEntry = timeseries[0];
                if (firstEntry.TryGetProperty("data", out var data) &&
                    data.TryGetProperty("instant", out var instant) &&
                    instant.TryGetProperty("details", out var details))
                {
                    var temperature = details.GetProperty("air_temperature").GetDouble();
                    var windSpeed = details.GetProperty("wind_speed").GetDouble();
                    var humidity = details.GetProperty("relative_humidity").GetDouble();
                    var cloudArea = details.GetProperty("cloud_area_fraction").GetDouble();

                    // Determine condition based on cloud coverage
                    string condition = cloudArea < 25 ? "Clear" :
                                     cloudArea < 75 ? "Partly cloudy" : "Cloudy";

                    return new WeatherData
                    {
                        Location = locationName,
                        Temperature = temperature,
                        Condition = condition,
                        WindSpeed = windSpeed,
                        Humidity = (int)humidity
                    };
                }
            }

            throw new Exception("No weather data found");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Weather API error: {ex.Message}");
            // Return null instead of mock data
            return null;
        }
    }

    public async Task<List<CompanyData>> SearchCompaniesAsync(string query)
    {
        try
        {
            // Brreg API returns JSON with _embedded.enheter array
            var response = await _httpClient.GetStringAsync($"https://data.brreg.no/enhetsregisteret/api/enheter?navn={query}&size=5");

            // Parse the JSON response
            using var jsonDoc = JsonDocument.Parse(response);
            var root = jsonDoc.RootElement;

            var companies = new List<CompanyData>();

            if (root.TryGetProperty("_embedded", out var embedded) &&
                embedded.TryGetProperty("enheter", out var enheter) &&
                enheter.ValueKind == JsonValueKind.Array)
            {
                foreach (var enhet in enheter.EnumerateArray())
                {
                    companies.Add(new CompanyData
                    {
                        Name = enhet.GetProperty("navn").GetString() ?? "",
                        OrganizationNumber = enhet.GetProperty("organisasjonsnummer").GetString() ?? "",
                        Address = BuildAddress(enhet),
                        Industry = enhet.TryGetProperty("naeringskode1", out var naering) ?
                            naering.GetProperty("beskrivelse").GetString() ?? "" : ""
                    });
                }
            }

            return companies;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Company search API error: {ex.Message}");
            // Return empty list instead of mock data
            return new List<CompanyData>();
        }
    }

    public async Task<CompanyData?> GetCompanyInfoAsync(string orgNumber)
    {
        try
        {
            var response = await _httpClient.GetStringAsync($"https://data.brreg.no/enhetsregisteret/api/enheter/{orgNumber}");

            using var jsonDoc = JsonDocument.Parse(response);
            var enhet = jsonDoc.RootElement;

            return new CompanyData
            {
                Name = enhet.GetProperty("navn").GetString() ?? "",
                OrganizationNumber = enhet.GetProperty("organisasjonsnummer").GetString() ?? "",
                Address = BuildAddress(enhet),
                Industry = enhet.TryGetProperty("naeringskode1", out var naering) ?
                    naering.GetProperty("beskrivelse").GetString() ?? "" : ""
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Company info API error: {ex.Message}");
            // Return null instead of mock data
            return null;
        }
    }

    public async Task<string> GetPlanetNameAsync(string url)
    {
        try
        {
            var response = await _httpClient.GetStringAsync(url);
            using var jsonDoc = JsonDocument.Parse(response);
            return jsonDoc.RootElement.GetProperty("name").GetString() ?? url;
        }
        catch
        {
            return url;
        }
    }

    public async Task<List<StarWarsCharacter>> SearchStarWarsDataAsync(string query)
    {
        try
        {
            // Using SWAPI for Star Wars character search
            var response = await _httpClient.GetStringAsync($"https://swapi.info/api/people/?search={query}");

            using var jsonDoc = JsonDocument.Parse(response);
            var root = jsonDoc.RootElement;

            var characters = new List<StarWarsCharacter>();

            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var person in root.EnumerateArray())
                {
                    var character = new StarWarsCharacter
                    {
                        Id = person.GetProperty("url").GetString()?.Split('/').Last() ?? "unknown",
                        Type = "people",
                        Url = person.GetProperty("url").GetString() ?? "",
                        Name = person.GetProperty("name").GetString() ?? "Unknown",
                        Details = new Dictionary<string, string>
                        {
                            ["Height"] = person.GetProperty("height").GetString() ?? "",
                            ["Mass"] = person.GetProperty("mass").GetString() ?? "",
                            ["Hair Color"] = person.GetProperty("hair_color").GetString() ?? "",
                            ["Skin Color"] = person.GetProperty("skin_color").GetString() ?? "",
                            ["Eye Color"] = person.GetProperty("eye_color").GetString() ?? "",
                            ["Birth Year"] = person.GetProperty("birth_year").GetString() ?? "",
                            ["Gender"] = person.GetProperty("gender").GetString() ?? "",
                            ["Homeworld"] = person.GetProperty("homeworld").GetString() ?? "",
                            ["Films"] = string.Join(", ", person.GetProperty("films").EnumerateArray().Select(f => f.GetString()).ToArray())
                        }
                    };
                    characters.Add(character);
                }
            }

            return characters;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Star Wars search API error: {ex.Message}");
            // Return empty list instead of mock data
            return new List<StarWarsCharacter>();
        }
    }

    public async Task<string> ResolveFilmTitlesAsync(string filmUrlsCsv)
    {
        try
        {
            var filmUrls = filmUrlsCsv.Split(", ");
            var movieTitles = new List<string>();

            foreach (var url in filmUrls)
            {
                if (!string.IsNullOrEmpty(url))
                {
                    try
                    {
                        var response = await _httpClient.GetStringAsync(url);
                        using var jsonDoc = JsonDocument.Parse(response);
                        var title = jsonDoc.RootElement.GetProperty("title").GetString();
                        if (!string.IsNullOrEmpty(title))
                        {
                            movieTitles.Add(title);
                        }
                    }
                    catch
                    {
                        // Skip failed film fetches
                        continue;
                    }
                }
            }

            // Sort by episode order (rough chronological order)
            var episodeOrder = new Dictionary<string, int>
            {
                {"A New Hope", 4},
                {"The Empire Strikes Back", 5},
                {"Return of the Jedi", 6},
                {"The Phantom Menace", 1},
                {"Attack of the Clones", 2},
                {"Revenge of the Sith", 3},
                {"The Force Awakens", 7},
                {"The Last Jedi", 8},
                {"The Rise of Skywalker", 9}
            };

            movieTitles.Sort((a, b) =>
            {
                var aOrder = episodeOrder.TryGetValue(a, out var orderA) ? orderA : 99;
                var bOrder = episodeOrder.TryGetValue(b, out var orderB) ? orderB : 99;
                return aOrder.CompareTo(bOrder);
            });

            return string.Join(", ", movieTitles);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Film title resolution error: {ex.Message}");
            return "Unable to retrieve movie list";
        }
    }

    public async Task<List<StarWarsCharacter>> SearchStarWarsEntitiesAsync(string query, string entityType)
    {
        try
        {
            // Call appropriate SWAPI endpoint based on entity type
            var response = await _httpClient.GetStringAsync($"https://swapi.info/api/{entityType}/?search={query}");

            using var jsonDoc = JsonDocument.Parse(response);
            var root = jsonDoc.RootElement;

            var entities = new List<StarWarsCharacter>();

            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in root.EnumerateArray())
                {
                    if (entityType == "people")
                    {
                        // Character parsing
                        var character = new StarWarsCharacter
                        {
                            Id = item.GetProperty("url").GetString()?.Split('/').Last() ?? "unknown",
                            Type = "people",
                            Url = item.GetProperty("url").GetString() ?? "",
                            Name = item.GetProperty("name").GetString() ?? "Unknown",
                            Details = new Dictionary<string, string>
                            {
                                ["Height"] = item.GetProperty("height").GetString() ?? "",
                                ["Mass"] = item.GetProperty("mass").GetString() ?? "",
                                ["Hair Color"] = item.GetProperty("hair_color").GetString() ?? "",
                                ["Skin Color"] = item.GetProperty("skin_color").GetString() ?? "",
                                ["Eye Color"] = item.GetProperty("eye_color").GetString() ?? "",
                                ["Birth Year"] = item.GetProperty("birth_year").GetString() ?? "",
                                ["Gender"] = item.GetProperty("gender").GetString() ?? "",
                                ["Homeworld"] = item.GetProperty("homeworld").GetString() ?? "",
                                ["Films"] = string.Join(", ", item.GetProperty("films").EnumerateArray().Select(f => f.GetString()).ToArray())
                            }
                        };
                        entities.Add(character);
                    }
                    else if (entityType == "films")
                    {
                        // Film parsing
                        var film = new StarWarsCharacter
                        {
                            Id = item.GetProperty("url").GetString()?.Split('/').Last() ?? "unknown",
                            Type = "films",
                            Url = item.GetProperty("url").GetString() ?? "",
                            Name = item.GetProperty("title").GetString() ?? "Unknown",
                            Details = new Dictionary<string, string>
                            {
                                ["Title"] = item.GetProperty("title").GetString() ?? "",
                                ["Episode ID"] = item.GetProperty("episode_id").GetInt32().ToString(),
                                ["Director"] = item.GetProperty("director").GetString() ?? "",
                                ["Producer"] = item.GetProperty("producer").GetString() ?? "",
                                ["Release Date"] = item.GetProperty("release_date").GetString() ?? ""
                            }
                        };
                        entities.Add(film);
                    }
                }
            }

            return entities;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Star Wars entities search API error: {ex.Message}");
            // Return empty list instead of mock data
            return new List<StarWarsCharacter>();
        }
    }

    private string BuildAddress(JsonElement enhet)
    {
        var addressParts = new List<string>();

        if (enhet.TryGetProperty("forretningsadresse", out var addr))
        {
            if (addr.TryGetProperty("adresse", out var streets) && streets.ValueKind == JsonValueKind.Array)
            {
                foreach (var street in streets.EnumerateArray())
                {
                    addressParts.Add(street.GetString() ?? "");
                }
            }

            if (addr.TryGetProperty("postnummer", out var zip))
            {
                addressParts.Add(zip.GetString() ?? "");
            }

            if (addr.TryGetProperty("poststed", out var city))
            {
                addressParts.Add(city.GetString() ?? "");
            }
        }

        return string.Join(", ", addressParts.Where(p => !string.IsNullOrEmpty(p)));
    }
}