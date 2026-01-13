using ExternalApiHub.Models;

namespace ExternalApiHub.Services.Company;

public interface IBrregService
{
    Task<CompanySearchResult> SearchCompaniesAsync(string name, int page = 0, int size = 20);
    Task<ExternalApiHub.Models.Company?> GetCompanyDetailsAsync(string organisasjonsnummer);
}