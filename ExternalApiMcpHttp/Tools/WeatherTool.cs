using ExternalApiMcpHttp.Models;
using ExternalApiMcpHttp.Services;
using System.Text.Json;

namespace ExternalApiMcpHttp.Tools;

public class WeatherTool(ApiClientService apiClient) : IMcpTool
{
    private readonly ApiClientService _apiClient = apiClient;

    public string Description => "Get weather forecast for any location on earth";

    public object InputSchema => new
    {
        type = "object",
        properties = new
        {
            location = new { type = "string", description = "City name or location (anywhere on earth)" },
            latitude = new { type = "number", description = "Latitude coordinate" },
            longitude = new { type = "number", description = "Longitude coordinate" }
        }
    };

    public async Task<object> ExecuteAsync(Dictionary<string, object> arguments)
    {
        // Priority 1: Direct coordinates (works for any location on earth)
        if (arguments.TryGetValue("latitude", out var latObj) &&
            arguments.TryGetValue("longitude", out var lonObj))
        {
            double lat = 0, lon = 0;
            bool latOk = false, lonOk = false;

            if (latObj is double d) { lat = d; latOk = true; }
            else if (latObj is JsonElement elem && elem.ValueKind == JsonValueKind.Number) { lat = elem.GetDouble(); latOk = true; }
            else if (double.TryParse(latObj.ToString(), out lat)) { latOk = true; }

            if (lonObj is double dd) { lon = dd; lonOk = true; }
            else if (lonObj is JsonElement elem && elem.ValueKind == JsonValueKind.Number) { lon = elem.GetDouble(); lonOk = true; }
            else if (double.TryParse(lonObj.ToString(), out lon)) { lonOk = true; }

            if (latOk && lonOk)
            {
                string locationName = "";
                if (arguments.TryGetValue("location", out var nameObj))
                {
                    if (nameObj is string s) locationName = s;
                    else if (nameObj is JsonElement elem && elem.ValueKind == JsonValueKind.String) locationName = elem.GetString() ?? "";
                    else locationName = nameObj.ToString();
                }
                if (string.IsNullOrEmpty(locationName)) locationName = $"{lat:F4}, {lon:F4}";

                var weather = await _apiClient.GetWeatherAsync(lat, lon, locationName);

                if (weather != null)
                {
                    return new[]
                    {
                        new
                        {
                            type = "text",
                            text = $"Weather at {weather.Location}: {weather.Temperature}°C, {weather.Condition}, Wind: {weather.WindSpeed} m/s, Humidity: {weather.Humidity}%"
                        }
                    };
                }
                else
                {
                    return new[]
                    {
                        new
                        {
                            type = "text",
                            text = $"Unable to retrieve weather data for coordinates {lat:F4}, {lon:F4}."
                        }
                    };
                }
            }
        }

        // Priority 2: City name resolution via Nominatim
        if (arguments.TryGetValue("location", out var locationObj))
        {
            string locationQuery = "";
            if (locationObj is string s) locationQuery = s;
            else if (locationObj is JsonElement elem && elem.ValueKind == JsonValueKind.String) locationQuery = elem.GetString() ?? "";
            else locationQuery = locationObj.ToString();

            // Attempt geocoding via Yr.no
            var locationInfo = await _apiClient.ResolveLocationAsync(locationQuery);
            if (locationInfo.HasValue)
            {
                // Get real weather data
                var weather = await _apiClient.GetWeatherAsync(
                    locationInfo.Value.lat, locationInfo.Value.lon, locationInfo.Value.displayName);

                if (weather != null)
                {
                    return new[]
                    {
                        new
                        {
                            type = "text",
                            text = $"Weather in {weather.Location}: {weather.Temperature}°C, {weather.Condition}, Wind: {weather.WindSpeed} m/s, Humidity: {weather.Humidity}%"
                        }
                    };
                }
                else
                {
                    return new[]
                    {
                        new
                        {
                            type = "text",
                            text = $"Unable to retrieve weather data for {locationInfo.Value.displayName}."
                        }
                    };
                }
            }
            else
            {
                // Fallback: Guide user to provide coordinates
                return new[]
                {
                    new
                    {
                        type = "text",
                        text = $"Could not find '{locationQuery}' in Yr.no's location database. Please provide latitude and longitude coordinates for this location, or try a different spelling/major nearby city."
                    }
                };
            }
        }

        return new[]
        {
            new
            {
                type = "text",
                text = "Please specify a location name or provide latitude and longitude coordinates."
            }
        };
    }
}
