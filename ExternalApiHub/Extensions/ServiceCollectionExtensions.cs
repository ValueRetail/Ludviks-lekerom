using System.Reflection;
using ExternalApiHub.Services.Weather;
using ExternalApiHub.Services.Company;
using ExternalApiHub.Services.Auth;
using ExternalApiHub.Services.Legal;

namespace ExternalApiHub.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Add core services
        services.AddMemoryCache();
        services.AddProblemDetails();
        
        // Auto-register all services that match naming convention
        RegisterServicesAutomatically(services);
        
        // Register HTTP clients for external APIs
        RegisterHttpClients(services, configuration);
        
        return services;
    }
    
    private static void RegisterServicesAutomatically(IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();
        
        // Find all interfaces starting with 'I' and their implementations
        var serviceTypes = assembly.GetTypes()
            .Where(t => t.IsInterface && t.Name.StartsWith("I") && t.Name.EndsWith("Service"))
            .ToList();
        
        foreach (var interfaceType in serviceTypes)
        {
            // Find the implementation (e.g., IYrService -> YrService)
            var implementationType = assembly.GetTypes()
                .FirstOrDefault(t => !t.IsInterface 
                    && interfaceType.IsAssignableFrom(t)
                    && t.Name == interfaceType.Name[1..]); // Remove 'I' prefix
            
            if (implementationType != null)
            {
                services.AddScoped(interfaceType, implementationType);
            }
        }
    }
    
    private static void RegisterHttpClients(IServiceCollection services, IConfiguration configuration)
    {
        // Yr.no HTTP Client
        services.AddHttpClient<IYrService, YrService>(client =>
        {
            client.BaseAddress = new Uri(configuration["ExternalApis:Yr:BaseUrl"] 
                ?? "https://api.met.no/");
            client.DefaultRequestHeaders.Add("User-Agent", 
                configuration["ExternalApis:Yr:UserAgent"] ?? "ExternalApiHub/1.0");
        });
        
        // Brreg HTTP Client
        services.AddHttpClient<IBrregService, BrregService>(client =>
        {
            client.BaseAddress = new Uri(configuration["ExternalApis:Brreg:BaseUrl"] 
                ?? "https://data.brreg.no/enhetsregisteret/api/");
            client.DefaultRequestHeaders.Add("User-Agent", "ExternalApiHub/1.0 (contact@externalapihub.com)");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        });
        
        // Star Wars HTTP Client
        services.AddHttpClient<IStarWarsService, StarWarsService>(client =>
        {
            client.DefaultRequestHeaders.Add("User-Agent", "ExternalApiHub/1.0 (contact@externalapihub.com)");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        })
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        });
    }
}