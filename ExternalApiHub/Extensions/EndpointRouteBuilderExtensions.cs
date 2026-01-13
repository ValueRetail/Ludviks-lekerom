using System.Reflection;

public interface IEndpointDefinition
{
    void DefineEndpoints(IEndpointRouteBuilder app);
}

public static class EndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder app)
    {
        var assembly = Assembly.GetExecutingAssembly();
        
        // Find all classes that implement IEndpointDefinition
        var endpointDefinitions = assembly.GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface 
                && typeof(IEndpointDefinition).IsAssignableFrom(t))
            .Select(Activator.CreateInstance)
            .Cast<IEndpointDefinition>()
            .ToList();
        
        // Register all endpoints
        foreach (var definition in endpointDefinitions)
        {
            definition.DefineEndpoints(app);
        }
        
        return app;
    }
}