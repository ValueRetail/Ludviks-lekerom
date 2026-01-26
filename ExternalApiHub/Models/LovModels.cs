using System.Text.Json.Serialization;

namespace ExternalApiHub.Models;

// SWAPI Models
public record SwapiSearchResult
{
    public int Count { get; init; }
    public string? Next { get; init; }
    public string? Previous { get; init; }
    public List<SwapiEntity>? Results { get; init; }
}

public record SwapiEntity
{
    public string? Name { get; init; }
    public string? Title { get; init; }
    public string? Height { get; init; }
    public string? Mass { get; init; }
    [JsonPropertyName("hair_color")]
    public string? HairColor { get; init; }
    [JsonPropertyName("skin_color")]
    public string? SkinColor { get; init; }
    [JsonPropertyName("eye_color")]
    public string? EyeColor { get; init; }
    [JsonPropertyName("birth_year")]
    public string? BirthYear { get; init; }
    public string? Gender { get; init; }
    public int? EpisodeId { get; init; }
    public string? OpeningCrawl { get; init; }
    public string? Director { get; init; }
    public string? Producer { get; init; }
    public string? ReleaseDate { get; init; }
    public string? RotationPeriod { get; init; }
    public string? OrbitalPeriod { get; init; }
    public string? Diameter { get; init; }
    public string? Climate { get; init; }
    public string? Gravity { get; init; }
    public string? Terrain { get; init; }
    public string? SurfaceWater { get; init; }
    public string? Population { get; init; }
    public string? Url { get; init; }
}

// Star Wars Models
public record StarWarsEntity
{
    public string? Id { get; init; }
    public string? Name { get; init; }
    public string? Type { get; init; }
    public string? Details { get; init; }
    public string? Url { get; init; }
}

public record StarWarsSearchResult
{
    public List<StarWarsEntity>? Entities { get; init; }
    public int TotalCount { get; init; }
    public string? Next { get; init; }
    public string? Previous { get; init; }
}