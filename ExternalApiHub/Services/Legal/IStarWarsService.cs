using ExternalApiHub.Models;

namespace ExternalApiHub.Services.Legal;

public interface IStarWarsService
{
    Task<StarWarsSearchResult> SearchStarWarsEntitiesAsync(string entityType, string query, int page = 1);
    Task<StarWarsEntity?> GetStarWarsEntityAsync(string entityType, string id);
}