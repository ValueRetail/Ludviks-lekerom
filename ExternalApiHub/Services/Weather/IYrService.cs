using ExternalApiHub.Models;

namespace ExternalApiHub.Services.Weather;

public interface IYrService
{
    Task<WeatherData> GetForecastAsync(double latitude, double longitude);
}