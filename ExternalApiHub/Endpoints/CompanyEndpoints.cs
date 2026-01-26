using ExternalApiHub.Extensions;
using ExternalApiHub.Services.Company;
using ExternalApiHub.Models;

namespace ExternalApiHub.Endpoints;

public class CompanyEndpoints : IEndpointDefinition
{
    public void DefineEndpoints(IEndpointRouteBuilder app)
    {
        var companyGroup = app.MapGroup("/api/company")
            .WithTags("Company")
            .RequireAuthorization(); // Protect with JWT

        companyGroup.MapGet("/search", SearchCompanies)
            .WithName("SearchCompanies")
            .WithSummary("Search for companies by name")
            .Produces<CompanySearchResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status503ServiceUnavailable);

        companyGroup.MapGet("/details/{organisasjonsnummer}", GetCompanyDetails)
            .WithName("GetCompanyDetails")
            .WithSummary("Get detailed information about a specific company")
            .Produces<object>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status503ServiceUnavailable);
    }

    private static async Task<IResult> SearchCompanies(
        string name,
        int? page,
        int? size,
        IBrregService brregService,
        ILogger<CompanyEndpoints> logger)
    {
        // Check if name is an organization number (9 digits)
        var isOrgNumber = name.Length == 9 && long.TryParse(name, out _);

        if (string.IsNullOrWhiteSpace(name))
        {
            return Results.BadRequest("Company name or organization number is required");
        }

        if (!isOrgNumber && name.Length < 3)
        {
            return Results.BadRequest("Company name must be at least 3 characters long");
        }

        // Set defaults for pagination
        var pageNumber = page ?? 0;
        var pageSize = size ?? 20;

        // Validate pagination parameters
        if (pageNumber < 0)
        {
            return Results.BadRequest("Page number cannot be negative");
        }

        if (pageSize < 1 || pageSize > 100)
        {
            return Results.BadRequest("Page size must be between 1 and 100");
        }

        try
        {
            if (isOrgNumber)
            {
                // Get single company by org number
                var company = await brregService.GetCompanyDetailsAsync(name);
                if (company == null)
                {
                    return Results.NotFound($"Company with organization number {name} not found");
                }

                var companies = new List<FrontendCompany>
                {
                    new FrontendCompany
                    {
                        id = company.Organisasjonsnummer,
                        name = company.Navn,
                        organizationNumber = company.Organisasjonsnummer,
                        address = company.Postadresse != null ? $"{string.Join(", ", company.Postadresse.Adresse ?? new List<string>())} {company.Postadresse?.Postnummer} {company.Postadresse?.Poststed}" : null
                    }
                };

                return Results.Ok(new
                {
                    companies = companies,
                    totalCount = 1,
                    page = 0,
                    pageSize = 1
                });
            }
            else
            {
                // Search by name
                var searchResult = await brregService.SearchCompaniesAsync(name, pageNumber, pageSize);
                logger.LogInformation("Search result: _embedded.Enheter count = {Count}", searchResult._embedded?.Enheter?.Count ?? 0);
                logger.LogInformation("Page: {Page}", searchResult.Page);
                var companies = searchResult._embedded?.Enheter?.Where(c => c.Organisasjonsnummer != null).Select(c => new FrontendCompany
                {
                    id = c.Organisasjonsnummer,
                name = c.Navn,
                organizationNumber = c.Organisasjonsnummer,
                address = c.Postadresse != null ? $"{string.Join(", ", c.Postadresse.Adresse ?? new List<string>())} {c.Postadresse?.Postnummer} {c.Postadresse?.Poststed}" : null
            }).ToList();
            logger.LogInformation("Filtered companies: {Count}", companies?.Count ?? 0);
            var response = new CompanySearchResponse
            {
                Companies = companies,
                Total = searchResult.Page?.TotalElements ?? 0,
                Page = searchResult.Page?.Number ?? 0,
                PageSize = searchResult.Page?.Size ?? 0
            };
             logger.LogInformation("Response: Companies count = {Count}, Total = {Total}", response.Companies?.Count ?? 0, response.Total);
             return Results.Ok(response);
             }
         }
         catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Failed to search companies for name '{Name}'", name);
            return Results.Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Company registry service unavailable");
        }
    }

    private static async Task<IResult> GetCompanyDetails(
        string organisasjonsnummer,
        IBrregService brregService,
        ILogger<CompanyEndpoints> logger)
    {
        if (string.IsNullOrWhiteSpace(organisasjonsnummer))
        {
            return Results.BadRequest("Organization number is required");
        }

        // Basic validation for Norwegian organization numbers (9 digits)
        if (!System.Text.RegularExpressions.Regex.IsMatch(organisasjonsnummer, @"^\d{9}$"))
        {
            return Results.BadRequest("Organization number must be exactly 9 digits");
        }

        try
        {
            var company = await brregService.GetCompanyDetailsAsync(organisasjonsnummer);

            if (company == null)
            {
                return Results.NotFound($"Company with organization number '{organisasjonsnummer}' not found");
            }

            var result = new
            {
                id = company.Organisasjonsnummer,
                name = company.Navn,
                organizationNumber = company.Organisasjonsnummer,
                address = company.Postadresse != null ? $"{string.Join(", ", company.Postadresse.Adresse ?? new List<string>())} {company.Postadresse?.Postnummer} {company.Postadresse?.Poststed}" : null
            };

            return Results.Ok(result);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Failed to get company details for '{Organisasjonsnummer}'", organisasjonsnummer);
            return Results.Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Company registry service unavailable");
        }
    }
}