using System.Text.Json.Serialization;

namespace ExternalApiHub.Models;

public record WeatherForecast
{
    public string? Type { get; init; }
    public Geometry? Geometry { get; init; }
    public Properties? Properties { get; init; }
}

public record Geometry
{
    public string? Type { get; init; }
    public double[]? Coordinates { get; init; }
}

public record Properties
{
    public Meta? Meta { get; init; }
    public Timeseries[]? Timeseries { get; init; }
}

public record Meta
{
    [JsonPropertyName("updated_at")]
    public DateTime UpdatedAt { get; init; }
    public Units? Units { get; init; }
}

public record Units
{
    [JsonPropertyName("air_pressure_at_sea_level")]
    public string? AirPressureAtSeaLevel { get; init; }
    [JsonPropertyName("air_temperature")]
    public string? AirTemperature { get; init; }
    [JsonPropertyName("cloud_area_fraction")]
    public string? CloudAreaFraction { get; init; }
    [JsonPropertyName("precipitation_amount")]
    public string? PrecipitationAmount { get; init; }
    [JsonPropertyName("relative_humidity")]
    public string? RelativeHumidity { get; init; }
    [JsonPropertyName("wind_from_direction")]
    public string? WindFromDirection { get; init; }
    [JsonPropertyName("wind_speed")]
    public string? WindSpeed { get; init; }
}

public record Timeseries
{
    public DateTime Time { get; init; }
    public Data? Data { get; init; }
}

public record Data
{
    public Instant? Instant { get; init; }
    [JsonPropertyName("next_1_hours")]
    public Next1Hours? Next1Hours { get; init; }
    [JsonPropertyName("next_6_hours")]
    public Next6Hours? Next6Hours { get; init; }
    [JsonPropertyName("next_12_hours")]
    public Next12Hours? Next12Hours { get; init; }
}

public record Instant
{
    public Details? Details { get; init; }
}

public record Details
{
    [JsonPropertyName("air_pressure_at_sea_level")]
    public double? AirPressureAtSeaLevel { get; init; }
    [JsonPropertyName("air_temperature")]
    public double? AirTemperature { get; init; }
    [JsonPropertyName("cloud_area_fraction")]
    public double? CloudAreaFraction { get; init; }
    [JsonPropertyName("precipitation_amount")]
    public double? PrecipitationAmount { get; init; }
    [JsonPropertyName("relative_humidity")]
    public double? RelativeHumidity { get; init; }
    [JsonPropertyName("wind_from_direction")]
    public double? WindFromDirection { get; init; }
    [JsonPropertyName("wind_speed")]
    public double? WindSpeed { get; init; }
}

public record Summary
{
    [JsonPropertyName("symbol_code")]
    public string? SymbolCode { get; init; }
}

public record Next1Hours
{
    public Summary? Summary { get; init; }
    public Details? Details { get; init; }
}

public record Next6Hours
{
    public Summary? Summary { get; init; }
    public Details? Details { get; init; }
}

public record Next12Hours
{
    public Summary? Summary { get; init; }
    public Details? Details { get; init; }
}

public record WeatherData
{
    public double? Temperature { get; init; }
    public string? Symbol { get; init; }
    public List<ForecastItem>? Forecast { get; init; }
}

public record ForecastItem
{
    public string? Time { get; init; }
    public double? Temperature { get; init; }
    public string? Symbol { get; init; }
}