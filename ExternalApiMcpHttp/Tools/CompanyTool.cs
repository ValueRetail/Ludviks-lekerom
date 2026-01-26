using ExternalApiMcpHttp.Models;
using ExternalApiMcpHttp.Services;
using System.Text.Json;

namespace ExternalApiMcpHttp.Tools;

public class CompanyTool(ApiClientService apiClient) : IMcpTool
{
    private readonly ApiClientService _apiClient = apiClient;

    public string Description => "Search Norwegian companies or get company info";

    public object InputSchema => new
    {
        type = "object",
        properties = new
        {
            query = new { type = "string", description = "Company name or organization number" },
            action = new { type = "string", @enum = new[] { "search", "info" }, description = "Action: search or info" }
        },
        required = new[] { "query", "action" }
    };

    public async Task<object> ExecuteAsync(Dictionary<string, object> arguments)
    {
        string query = "";
        string action = "search";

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
        if (arguments.TryGetValue("action", out var a))
        {
            if (a is string aStr)
            {
                action = aStr;
            }
            else if (a is JsonElement aElem && aElem.ValueKind == JsonValueKind.String)
            {
                action = aElem.GetString() ?? "search";
            }
        }

        if (action == "search")
        {
            var companies = await _apiClient.SearchCompaniesAsync(query);
            return new[]
            {
                new
                {
                    type = "text",
                    text = $"Found {companies.Count} companies: " + string.Join(", ", companies.Select(c => c.Name))
                }
            };
        }
        else if (action == "info")
        {
            var company = await _apiClient.GetCompanyInfoAsync(query);
            return new[]
            {
                new
                {
                    type = "text",
                    text = company != null ? $"Company: {company.Name}, Org#: {company.OrganizationNumber}, Address: {company.Address}, Industry: {company.Industry}" : "Company not found"
                }
            };
        }

        return new[] { new { type = "text", text = "Invalid action" } };
    }
}
