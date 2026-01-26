using ExternalApiMcp.Models;
using ExternalApiMcp.Services;
using System.Text.Json;

namespace ExternalApiMcp.Tools;

public class StarWarsTool(ApiClientService apiClient) : IMcpTool
{
    private readonly ApiClientService _apiClient = apiClient;

    public string Description => "Search Star Wars data";

    public object InputSchema => new
    {
        type = "object",
        properties = new
        {
            query = new { type = "string", description = "Search query for Star Wars characters" }
        },
        required = new[] { "query" }
    };

    public async Task<object> ExecuteAsync(Dictionary<string, object> arguments)
    {
        string query = "";
        if (arguments.TryGetValue("query", out var q) && q is string qStr)
        {
            query = qStr;
        }

        var documents = await _apiClient.SearchStarWarsDataAsync(query);

        return new[]
        {
            new
            {
                type = "text",
                text = $"Found {documents.Count} Star Wars characters: " + string.Join(", ", documents.Select(d => d.Title))
            }
        };
    }
}
