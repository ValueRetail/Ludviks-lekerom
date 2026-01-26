using ExternalApiMcp.Models;
using System.Net.Http.Json;
using System.Text.Json;
using System.Xml.Linq;

namespace ExternalApiMcp.Services;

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
                    characters.Add(new StarWarsCharacter
                    {
                        Title = $"{person.GetProperty("name").GetString()} - Star Wars Character",
                        Content = $"Name: {person.GetProperty("name").GetString()}, " +
                                  $"Birth Year: {person.GetProperty("birth_year").GetString()}, " +
                                  $"Homeworld: {person.GetProperty("homeworld").GetString()}",
                        Url = person.GetProperty("url").GetString() ?? ""
                    });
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