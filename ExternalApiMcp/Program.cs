using ExternalApiMcp.Models;
using ExternalApiMcp.Services;
using ExternalApiMcp.Tools;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using System.IO;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHttpClient<ApiClientService>(client =>
{
    client.DefaultRequestHeaders.UserAgent.ParseAdd("MCP-Weather-App/1.0");
});
builder.Services.AddSingleton<WeatherTool>();
builder.Services.AddSingleton<CompanyTool>();
builder.Services.AddSingleton<StarWarsTool>();

var host = builder.Build();

var weatherTool = host.Services.GetRequiredService<WeatherTool>();
var companyTool = host.Services.GetRequiredService<CompanyTool>();
var starWarsTool = host.Services.GetRequiredService<StarWarsTool>();

var tools = new Dictionary<string, IMcpTool>
{
    { "get_forecast", weatherTool },
    { "search_companies", companyTool },
    { "get_company_info", companyTool },
    { "search_star_wars", starWarsTool }
};

// MCP Protocol over stdio
await RunMcpServerAsync(tools);

static async Task RunMcpServerAsync(Dictionary<string, IMcpTool> tools)
{
    var stdin = Console.OpenStandardInput();
    var stdout = Console.OpenStandardOutput();
    var reader = new StreamReader(stdin);
    var writer = new StreamWriter(stdout) { AutoFlush = true };

    while (true)
    {
        var line = await reader.ReadLineAsync();
        if (line == null) break;

        Console.Error.WriteLine($"Received: {line}");

        try
        {
            var request = JsonSerializer.Deserialize<JsonElement>(line);

            if (request.TryGetProperty("method", out var method) && method.GetString() == "tools/list")
            {
                var toolList = tools.Select(t => new
                {
                    name = t.Key,
                    description = t.Value.Description,
                    inputSchema = t.Value.InputSchema
                });

                var response = new
                {
                    jsonrpc = "2.0",
                    id = request.GetProperty("id").GetInt32(),
                    result = new { tools = toolList }
                };

                await writer.WriteLineAsync(JsonSerializer.Serialize(response));
            }
            else if (request.TryGetProperty("method", out var method2) && method2.GetString() == "tools/call")
            {
                var toolName = request.GetProperty("params").GetProperty("name").GetString();
                var argumentsElement = request.GetProperty("params").GetProperty("arguments");

                // Parse arguments safely
                var argumentsJson = argumentsElement.GetRawText();
                Console.WriteLine($"Received arguments JSON: {argumentsJson}");
                File.AppendAllText("/tmp/mcp_debug.log", $"Raw arguments: {argumentsJson}\n");
                var arguments = JsonSerializer.Deserialize<Dictionary<string, object>>(argumentsJson) ?? new Dictionary<string, object>();
                Console.WriteLine("Arguments parsed successfully");
                File.AppendAllText("/tmp/mcp_debug.log", $"Parsed arguments: {string.Join(", ", arguments.Select(kv => $"{kv.Key}={kv.Value}"))}\n");

                if (tools.TryGetValue(toolName, out var tool))
                {
                    var result = await tool.ExecuteAsync(arguments);
                    var response = new
                    {
                        jsonrpc = "2.0",
                        id = request.GetProperty("id").GetInt32(),
                        result = new { content = result }
                    };

                    await writer.WriteLineAsync(JsonSerializer.Serialize(response));
                }
                else
                {
                    var errorResponse = new
                    {
                        jsonrpc = "2.0",
                        id = request.GetProperty("id").GetInt32(),
                        error = new { code = -32601, message = "Tool not found" }
                    };

                    await writer.WriteLineAsync(JsonSerializer.Serialize(errorResponse));
                }
            }
        }
        catch (Exception ex)
        {
            var errorResponse = new
            {
                jsonrpc = "2.0",
                id = 1,
                error = new { code = -32700, message = ex.Message }
            };

            await writer.WriteLineAsync(JsonSerializer.Serialize(errorResponse));
        }
    }
}