using ExternalApiHub.Extensions;
using ExternalApiHub.Services.Weather;
using ExternalApiHub.Models;

namespace ExternalApiHub.Endpoints;

public class WeatherEndpoints : IEndpointDefinition
{
    public void DefineEndpoints(IEndpointRouteBuilder app)
    {
        var weatherGroup = app.MapGroup("/api/weather")
            .WithTags("Weather")
            .RequireAuthorization(); // Protect with JWT
        
        weatherGroup.MapGet("/forecast", GetForecast)
            .WithName("GetWeatherForecast")
            .WithSummary("Get weather forecast for a location")
            .Produces<WeatherData>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status503ServiceUnavailable);
    }
    
    private static async Task<IResult> GetForecast(
        double lat, 
        double lon,
        IYrService yrService,
        ILogger<WeatherEndpoints> logger)
    {
        if (lat < -90 || lat > 90 || lon < -180 || lon > 180)
        {
            return Results.BadRequest("Invalid coordinates");
        }
        
        try
        {
            var forecast = await yrService.GetForecastAsync(lat, lon);
            return Results.Ok(forecast);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Failed to fetch weather data");
            return Results.Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Weather service unavailable");
        }
    }
}