using ExternalApiMcp.Models;
using ExternalApiMcp.Services;
using System.Text.Json;
using System.IO;

namespace ExternalApiMcp.Tools;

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
            if (double.TryParse(latObj.ToString(), out double lat) &&
                double.TryParse(lonObj.ToString(), out double lon))
            {
                string locationName = arguments.TryGetValue("location", out var nameObj) ?
                                     nameObj.ToString() : $"{lat:F4}, {lon:F4}";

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

        // Priority 2: City name resolution via Yr.no geonames
        if (arguments.TryGetValue("location", out var locationObj))
        {
            string locationQuery = locationObj.ToString();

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
