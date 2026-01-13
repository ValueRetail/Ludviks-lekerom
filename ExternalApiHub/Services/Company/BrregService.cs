using ExternalApiHub.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExternalApiHub.Services.Company;

public class BoolJsonConverter : JsonConverter<bool>
{
    public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var str = reader.GetString();
            return str == "true" || str == "1";
        }
        return reader.GetBoolean();
    }

    public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
    {
        writer.WriteBooleanValue(value);
    }
}

public class BrregService : IBrregService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly ILogger<BrregService> _logger;

    public BrregService(HttpClient httpClient, IMemoryCache cache, ILogger<BrregService> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _logger = logger;
    }

    public async Task<CompanySearchResult> SearchCompaniesAsync(string name, int page = 0, int size = 20)
    {
        var cacheKey = $"brreg_search_{name}_{page}_{size}";

        // Check cache first
        if (_cache.TryGetValue(cacheKey, out CompanySearchResult? cachedResult) && cachedResult != null)
        {
            _logger.LogInformation("Returning cached company search results for '{Name}'", name);
            return cachedResult;
        }

        // Build request URL
        var queryParams = new List<string>
        {
            $"navn={Uri.EscapeDataString(name)}",
            $"page={page}",
            $"size={size}"
        };

        var baseUrl = "https://data.brreg.no/enhetsregisteret/api";
        var url = $"{baseUrl}/enheter?{string.Join("&", queryParams)}";

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new BoolJsonConverter() }
        };

        try
        {
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<CompanySearchResult>(options);

            if (result != null)
            {
                // Cache for 1 hour (companies don't change that frequently)
                _cache.Set(cacheKey, result, TimeSpan.FromHours(1));
                _logger.LogInformation("Cached company search results for '{Name}'", name);
            }

            return result ?? new CompanySearchResult();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to search companies for name '{Name}'", name);
            throw;
        }
    }

    public async Task<ExternalApiHub.Models.Company?> GetCompanyDetailsAsync(string organisasjonsnummer)
    {
        var cacheKey = $"brreg_details_{organisasjonsnummer}";

        // Check cache first
        if (_cache.TryGetValue(cacheKey, out ExternalApiHub.Models.Company? cachedCompany) && cachedCompany != null)
        {
            _logger.LogInformation("Returning cached company details for '{Organisasjonsnummer}'", organisasjonsnummer);
            return cachedCompany;
        }

        var url = $"enheter/{organisasjonsnummer}";

        try
        {
            var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Company with organisasjonsnummer '{Organisasjonsnummer}' not found", organisasjonsnummer);
                return null;
            }

            response.EnsureSuccessStatusCode();

            var company = await response.Content.ReadFromJsonAsync<ExternalApiHub.Models.Company>();

            if (company != null)
            {
                // Cache for 24 hours (company details change infrequently)
                _cache.Set(cacheKey, company, TimeSpan.FromHours(24));
                _logger.LogInformation("Cached company details for '{Organisasjonsnummer}'", organisasjonsnummer);
            }

            return company;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to get company details for '{Organisasjonsnummer}'", organisasjonsnummer);
            throw;
        }
    }
}