using ExternalApiHub.Extensions;
using ExternalApiHub.Services.Legal;
using ExternalApiHub.Models;

namespace ExternalApiHub.Endpoints;

public class StarWarsEndpoints : IEndpointDefinition
{
    public void DefineEndpoints(IEndpointRouteBuilder app)
    {
        var starWarsGroup = app.MapGroup("/api/starwars")
            .WithTags("Star Wars");

        starWarsGroup.MapGet("/test", () => "Star Wars endpoint works")
            .WithName("TestStarWars");

        starWarsGroup.MapGet("/search", SearchStarWarsEntities)
            .WithName("SearchStarWarsEntities")
            .WithSummary("Search for Star Wars entities by type and query")
            .Produces<StarWarsSearchResult>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status503ServiceUnavailable);

        starWarsGroup.MapGet("/entity/{entityType}/{id}", GetStarWarsEntity)
            .WithName("GetStarWarsEntity")
            .WithSummary("Get detailed information about a specific Star Wars entity")
            .Produces<StarWarsEntity>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status503ServiceUnavailable);
    }

    private static async Task<IResult> SearchStarWarsEntities(
        string entityType,
        string query,
        int? page,
        IStarWarsService starWarsService,
        ILogger<StarWarsEndpoints> logger)
    {
        logger.LogInformation("SearchStarWarsEntities called with entityType={EntityType}, query={Query}", entityType, query);

        if (string.IsNullOrWhiteSpace(query))
        {
            return Results.BadRequest("Search query is required");
        }

        if (query.Length < 2)
        {
            return Results.BadRequest("Search query must be at least 2 characters long");
        }

        if (entityType != "people" && entityType != "films")
        {
            return Results.BadRequest("Entity type must be 'people' or 'films'");
        }

        var pageNumber = page ?? 1;

        if (pageNumber < 1)
        {
            return Results.BadRequest("Page number must be at least 1");
        }

        try
        {
            var searchResult = await starWarsService.SearchStarWarsEntitiesAsync(entityType, query, pageNumber);
            return Results.Ok(searchResult);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Failed to search Star Wars entities for query '{Query}' in {EntityType}", query, entityType);
            return Results.Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Star Wars information service unavailable");
        }
    }

    private static async Task<IResult> GetStarWarsEntity(
        string entityType,
        string id,
        IStarWarsService starWarsService,
        ILogger<StarWarsEndpoints> logger)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return Results.BadRequest("Entity ID is required");
        }

        if (entityType != "people" && entityType != "films")
        {
            return Results.BadRequest("Entity type must be 'people' or 'films'");
        }

        try
        {
            var entity = await starWarsService.GetStarWarsEntityAsync(entityType, id);

            if (entity == null)
            {
                return Results.NotFound($"Star Wars entity with ID '{id}' not found");
            }

            return Results.Ok(entity);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Failed to get Star Wars entity '{Id}' of type {EntityType}", id, entityType);
            return Results.Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Star Wars information service unavailable");
        }
    }
}