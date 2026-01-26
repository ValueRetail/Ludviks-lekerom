using System.Text.Json;
namespace ExternalApiMcpHttp.Models;

public interface IMcpTool
{
    string Description { get; }
    object InputSchema { get; }
    Task<object> ExecuteAsync(Dictionary<string, object> arguments);
}

public class WeatherData
{
    public string Location { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public string Condition { get; set; } = string.Empty;
    public double WindSpeed { get; set; }
    public int Humidity { get; set; }
}

public class CompanyData
{
    public string Name { get; set; } = string.Empty;
    public string OrganizationNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Industry { get; set; } = string.Empty;
}

public class StarWarsCharacter
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = "people";
    public string Url { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Dictionary<string, string> Details { get; set; } = new Dictionary<string, string>();
}
