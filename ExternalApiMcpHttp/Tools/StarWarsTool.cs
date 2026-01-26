using ExternalApiMcpHttp.Models;
using ExternalApiMcpHttp.Services;
using System.Text.Json;

namespace ExternalApiMcpHttp.Tools;

public class StarWarsTool(ApiClientService apiClient) : IMcpTool
{
    private readonly ApiClientService _apiClient = apiClient;

    public string Description => "Search Star Wars data";



    public object InputSchema => new
    {
        type = "object",
        properties = new
        {
            query = new { type = "string", description = "Search query for Star Wars entities" },
            entityType = new { type = "string", @enum = new[] { "people", "films" }, description = "Entity type: people or films" }
        },
        required = new[] { "query" }
    };

    public async Task<object> ExecuteAsync(Dictionary<string, object> arguments)
    {
        string query = "";
        string entityType = "people"; // default to characters

        if (arguments.TryGetValue("query", out var q))
        {
            if (q is string qStr)
            {
                query = qStr;
            }
            else if (q is JsonElement qElem && qElem.ValueKind == JsonValueKind.String)
            {
                query = qElem.GetString() ?? "";
            }
        }

        if (arguments.TryGetValue("entityType", out var et))
        {
            if (et is string etStr)
            {
                entityType = etStr;
            }
            else if (et is JsonElement etElem && etElem.ValueKind == JsonValueKind.String)
            {
                entityType = etElem.GetString() ?? "people";
            }
        }

        // Special handling for character movie queries
        if (entityType == "character_movies")
        {
            // Search for the character first
            var characters = await _apiClient.SearchStarWarsEntitiesAsync(query, "people");

            if (characters.Count == 0)
            {
                return new[]
                {
                    new
                    {
                        type = "text",
                        text = $"No Star Wars character found named '{query}'."
                    }
                };
            }

            // Take the first matching character
            var character = characters[0];

            // Extract film URLs from character details
            if (!character.Details.TryGetValue("Films", out var filmUrls) || string.IsNullOrEmpty(filmUrls))
            {
                return new[]
                {
                    new
                    {
                        type = "text",
                        text = $"{character.Name} doesn't appear in any Star Wars movies."
                    }
                };
            }

            // Resolve film URLs to movie titles
            var movieTitles = await _apiClient.ResolveFilmTitlesAsync(filmUrls);

            return new[]
            {
                new
                {
                    type = "text",
                    text = $"{character.Name} appears in: {movieTitles}"
                }
            };
        }

        var entities = await _apiClient.SearchStarWarsEntitiesAsync(query, entityType);

        if (entities.Count == 0)
        {
            var entityName = entityType == "films" ? "movies" : "characters";
            return new[]
            {
                new
                {
                    type = "text",
                    text = $"No Star Wars {entityName} found matching your query."
                }
            };
        }

        // Filter to entities that match the query
        var filteredEntities = entities.Where(c =>
            c.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            (entityType == "films" && c.Name.ToLower().Contains(query.ToLower()))).ToList();

        if (filteredEntities.Count == 0)
        {
            // If no exact matches, try partial matches or return top results
            filteredEntities = entities.Where(c =>
                c.Name.ToLower().Contains(query.ToLower())).Take(10).ToList();
        }

        var entityNamePlural = entityType == "films" ? "movie" : "character";
        var entityNamePlural2 = entityType == "films" ? "movies" : "characters";

        if (entityType == "films" && filteredEntities.Count == 1)
        {
            // Single movie - return detailed info
            var film = filteredEntities[0];
            var responseText = $"Found 1 Star Wars {entityNamePlural}:\n\n";
            responseText += $"{film.Name}\n";
            responseText += $"ID: {film.Id}\n";
            responseText += $"Type: {film.Type}\n";
            responseText += $"URL: {film.Url}\n";
            responseText += "Details:\n";

            foreach (var detail in film.Details)
            {
                responseText += $"{detail.Key}: {detail.Value}\n";
            }

            return new[]
            {
                new
                {
                    type = "text",
                    text = responseText.Trim()
                }
            };
        }
        else if (entityType == "films")
        {
            // Multiple movies - list all titles
            var responseText = $"Found {filteredEntities.Count} Star Wars {entityNamePlural2}:\n\n";

            foreach (var film in filteredEntities)
            {
                responseText += $"{film.Name}\n";
                responseText += $"ID: {film.Id}\n";
                responseText += $"Type: {film.Type}\n";
                responseText += $"URL: {film.Url}\n";
                responseText += "Details:\n";

                foreach (var detail in film.Details)
                {
                    responseText += $"{detail.Key}: {detail.Value}\n";
                }
                responseText += "\n";
            }

            return new[]
            {
                new
                {
                    type = "text",
                    text = responseText.Trim()
                }
            };
        }
        else
        {
            // Characters (existing logic)
            var responseText = $"Found {filteredEntities.Count} Star Wars {entityNamePlural2}:\n\n";

            foreach (var character in filteredEntities)
            {
                // Resolve homeworld to planet name
                if (character.Details.ContainsKey("Homeworld"))
                {
                    character.Details["Homeworld"] = await _apiClient.GetPlanetNameAsync(character.Details["Homeworld"]);
                }

                responseText += $"{character.Name}\n";
                responseText += $"ID: {character.Id}\n";
                responseText += $"Type: {character.Type}\n";
                responseText += $"URL: {character.Url}\n";
                responseText += "Details:\n";

                foreach (var detail in character.Details)
                {
                    responseText += $"{detail.Key}: {detail.Value}\n";
                }
                responseText += "\n";
            }

            return new[]
            {
                new
                {
                    type = "text",
                    text = responseText.Trim()
                }
            };
        }
    }
}
