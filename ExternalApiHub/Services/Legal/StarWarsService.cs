using ExternalApiHub.Models;
using System.Linq;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace ExternalApiHub.Services.Legal;

public class StarWarsService : IStarWarsService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly ILogger<StarWarsService> _logger;

    public StarWarsService(HttpClient httpClient, IMemoryCache cache, ILogger<StarWarsService> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _logger = logger;
    }

    public async Task<StarWarsSearchResult> SearchStarWarsEntitiesAsync(string entityType, string query, int page = 1)
    {
        var cacheKey = $"sw_search_{entityType}_{query}_{page}";

        // TEMP: Skip cache for debugging
        /*
        // Check cache first
        if (_cache.TryGetValue(cacheKey, out StarWarsSearchResult? cachedResult) && cachedResult != null)
        {
            _logger.LogInformation("Returning cached Star Wars search results for '{Query}' in {EntityType}", query, entityType);
            return cachedResult;
        }
        */

        _logger.LogInformation("Searching Star Wars for '{Query}' in {EntityType}", query, entityType);

        try
        {
            // Call SWAPI
            var url = $"https://swapi.dev/api/{entityType}/?search={Uri.EscapeDataString(query)}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            // Deserialize results
            var apiResult = await response.Content.ReadFromJsonAsync<SwapiSearchResult>();
            var entities = apiResult?.Results?.Select(r => new StarWarsEntity
            {
                Id = ExtractIdFromUrl(r.Url ?? ""),
                Name = r.Name ?? r.Title ?? "",
                Type = entityType,
                Url = r.Url ?? "",
                // Additional fields based on entity
                Details = entityType == "people" ? $"Height: {r.Height}, Mass: {r.Mass}, Hair Color: {r.HairColor}, Skin Color: {r.SkinColor}, Eye Color: {r.EyeColor}, Birth Year: {r.BirthYear}, Gender: {r.Gender}" :
                          entityType == "films" ? $"Episode ID: {r.EpisodeId}, Opening Crawl: {r.OpeningCrawl?.Substring(0, 200)}..., Director: {r.Director}, Producer: {r.Producer}, Release Date: {r.ReleaseDate}" :
                          $"Rotation Period: {r.RotationPeriod}, Orbital Period: {r.OrbitalPeriod}, Diameter: {r.Diameter}, Climate: {r.Climate}, Gravity: {r.Gravity}, Terrain: {r.Terrain}, Surface Water: {r.SurfaceWater}, Population: {r.Population}"
            }).ToList() ?? new List<StarWarsEntity>();

            var result = new StarWarsSearchResult
            {
                Entities = entities,
                TotalCount = apiResult?.Count ?? 0,
                Next = apiResult?.Next,
                Previous = apiResult?.Previous
            };

            // TEMP: Skip cache
            /*
            // Cache for 30 minutes
            _cache.Set(cacheKey, result, TimeSpan.FromMinutes(30));
            _logger.LogInformation("Cached Star Wars search results for '{Query}' in {EntityType}", query, entityType);
            */

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search Star Wars entities for '{Query}' in {EntityType}", query, entityType);
            throw;
        }
    }

    public async Task<StarWarsEntity?> GetStarWarsEntityAsync(string entityType, string id)
    {
        var cacheKey = $"sw_entity_{entityType}_{id}";

        // Check cache first
        if (_cache.TryGetValue(cacheKey, out StarWarsEntity? cachedEntity) && cachedEntity != null)
        {
            _logger.LogInformation("Returning cached Star Wars entity '{Id}' of type {EntityType}", id, entityType);
            return cachedEntity;
        }

        try
        {
            // Call SWAPI
            var url = $"https://swapi.dev/api/{entityType}/{id}";
            var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Star Wars entity '{Id}' of type {EntityType} not found", id, entityType);
                return null;
            }

            response.EnsureSuccessStatusCode();

            // Deserialize entity
            var entity = await response.Content.ReadFromJsonAsync<SwapiEntity>();
            var starWarsEntity = new StarWarsEntity
            {
                Id = id,
                Name = entity?.Name ?? entity?.Title ?? "",
                Type = entityType,
                Url = url,
                Details = BuildDetails(entity, entityType)
            };

            // Cache for 1 hour
            _cache.Set(cacheKey, starWarsEntity, TimeSpan.FromHours(1));
            _logger.LogInformation("Cached Star Wars entity '{Id}' of type {EntityType}", id, entityType);

            return starWarsEntity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get Star Wars entity '{Id}' of type {EntityType}", id, entityType);
            throw;
        }
    }

    private string ExtractIdFromUrl(string url)
    {
        var parts = url.TrimEnd('/').Split('/');
        return parts.Last();
    }

    private string BuildDetails(SwapiEntity? entity, string entityType)
    {
        if (entity == null) return "No details available";

        return entityType switch
        {
            "people" => $"Height: {entity.Height}, Mass: {entity.Mass}, Hair Color: {entity.HairColor}, Skin Color: {entity.SkinColor}, Eye Color: {entity.EyeColor}, Birth Year: {entity.BirthYear}, Gender: {entity.Gender}",
            "films" => $"Episode ID: {entity.EpisodeId}, Opening Crawl: {entity.OpeningCrawl?.Substring(0, 200)}..., Director: {entity.Director}, Producer: {entity.Producer}, Release Date: {entity.ReleaseDate}",
            "planets" => $"Rotation Period: {entity.RotationPeriod}, Orbital Period: {entity.OrbitalPeriod}, Diameter: {entity.Diameter}, Climate: {entity.Climate}, Gravity: {entity.Gravity}, Terrain: {entity.Terrain}, Surface Water: {entity.SurfaceWater}, Population: {entity.Population}",
            _ => "Details not available"
        };
    }
}