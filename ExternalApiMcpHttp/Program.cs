
using ExternalApiMcpHttp.Models;
using ExternalApiMcpHttp.Services;
using ExternalApiMcpHttp.Tools;
using System.Text.Json;

namespace ExternalApiMcpHttp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddHttpClient<ApiClientService>(client =>
        {
            client.DefaultRequestHeaders.UserAgent.ParseAdd("MCP-Weather-App/1.0");
        });
        builder.Services.AddSingleton<WeatherTool>();
        builder.Services.AddSingleton<CompanyTool>();
        builder.Services.AddSingleton<StarWarsTool>();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        // Get tools
        var weatherTool = app.Services.GetRequiredService<WeatherTool>();
        var companyTool = app.Services.GetRequiredService<CompanyTool>();
        var starWarsTool = app.Services.GetRequiredService<StarWarsTool>();

        var tools = new Dictionary<string, IMcpTool>
        {
            { "get_forecast", weatherTool },
            { "search_companies", companyTool },
            { "get_company_info", companyTool },
            { "search_star_wars", starWarsTool }
        };

        // MCP Tools endpoint
        app.MapGet("/mcp/tools", () =>
        {
            var toolList = tools.Select(t => new
            {
                name = t.Key,
                description = t.Value.Description,
                inputSchema = t.Value.InputSchema
            });

            return Results.Ok(new { tools = toolList });
        })
        .WithName("GetMcpTools")
        .WithOpenApi();

        // MCP Tool call endpoint
        app.MapPost("/mcp/tools/{toolName}/call", async (string toolName, JsonElement? request) =>
        {
            try
            {
                Console.WriteLine($"Tool call: {toolName}");

                if (tools.TryGetValue(toolName, out var tool))
                {
                    // Parse arguments
                    var arguments = new Dictionary<string, object>();
                    if (request.HasValue && request.Value.TryGetProperty("arguments", out var argsElement))
                    {
                        var argsJson = argsElement.GetRawText();
                        arguments = JsonSerializer.Deserialize<Dictionary<string, object>>(argsJson) ?? new Dictionary<string, object>();
                    }

                    var result = await tool.ExecuteAsync(arguments);
                    return Results.Ok(new { result = result });
                }
                else
                {
                    return Results.NotFound(new { error = "Tool not found" });
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Tool execution error: {ex.Message}");
                return Results.Problem($"Failed to execute tool: {ex.Message}");
            }
        })
        .WithName("CallMcpTool")
        .WithOpenApi();

        app.Run();
    }
}
