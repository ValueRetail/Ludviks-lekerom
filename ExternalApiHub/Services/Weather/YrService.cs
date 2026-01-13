using System.Text.Json;
using ExternalApiHub.Models;
using Microsoft.Extensions.Caching.Memory;

namespace ExternalApiHub.Services.Weather;

public class YrService : IYrService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly ILogger<YrService> _logger;

    public YrService(HttpClient httpClient, IMemoryCache cache, ILogger<YrService> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _logger = logger;
    }

    public async Task<WeatherData> GetForecastAsync(double latitude, double longitude)
    {
        var cacheKey = $"weather_{latitude:F2}_{longitude:F2}";
        
        // Check cache first
        if (_cache.TryGetValue(cacheKey, out WeatherForecast? cachedForecast) 
            && cachedForecast != null)
        {
            _logger.LogInformation("Returning cached weather data for {Lat}, {Lon}", latitude, longitude);
            return TransformForecast(cachedForecast);
        }
        
        // Build request URL: /weatherapi/locationforecast/2.0/compact?lat={lat}&lon={lon}
        var url = $"/weatherapi/locationforecast/2.0/compact?lat={latitude}&lon={longitude}";
        
        // Make HTTP GET request
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        
        // Deserialize JSON response
        var json = await response.Content.ReadAsStringAsync();
        var forecast = JsonSerializer.Deserialize<WeatherForecast>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        
        if (forecast == null)
        {
            throw new Exception("Failed to deserialize weather data");
        }
        
        // Cache result for 30 minutes
        _cache.Set(cacheKey, forecast, TimeSpan.FromMinutes(30));
        
        return TransformForecast(forecast);
    }

    private static WeatherData TransformForecast(WeatherForecast forecast)
    {
        var timeseries = forecast.Properties?.Timeseries;
        if (timeseries == null || timeseries.Length == 0)
        {
            return new WeatherData
            {
                Temperature = null,
                Symbol = null,
                Forecast = new List<ForecastItem>()
            };
        }

        var current = timeseries[0];
        var currentTemp = current.Data?.Instant?.Details?.AirTemperature;
        var currentSymbol = current.Data?.Next1Hours?.Summary?.SymbolCode;

        var forecastItems = timeseries.Skip(1).Take(4).Select(ts => new ForecastItem
        {
            Time = ts.Time.ToString("HH:mm"),
            Temperature = ts.Data?.Instant?.Details?.AirTemperature,
            Symbol = ts.Data?.Next1Hours?.Summary?.SymbolCode
        }).ToList();

        return new WeatherData
        {
            Temperature = currentTemp,
            Symbol = currentSymbol,
            Forecast = forecastItems
        };
    }
}