using ExternalApiHub.Extensions;
using ExternalApiHub.Services.Auth;
using ExternalApiHub.Models;
using Microsoft.AspNetCore.Http;

namespace ExternalApiHub.Endpoints;

public class AuthEndpoints : IEndpointDefinition
{
    public void DefineEndpoints(IEndpointRouteBuilder app)
    {
        var authGroup = app.MapGroup("/api/auth")
            .WithTags("Authentication");

        authGroup.MapPost("/login", Login)
            .WithName("Login")
            .WithSummary("Authenticate and get JWT token")
            .WithDescription("Accepts email and password, returns JWT token for API access. For demo purposes, any non-empty email/password combination is accepted.")
            .Produces<LoginResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized);
    }

    private static async Task<IResult> Login(
        LoginRequest request,
        IAuthService authService,
        ILogger<AuthEndpoints> logger,
        IHttpContextAccessor httpContextAccessor)
    {
        if (request == null)
        {
            return Results.BadRequest("Login request is required");
        }

        try
        {
            var response = await authService.AuthenticateAsync(request);

            if (response == null)
            {
                logger.LogWarning("Authentication failed for email '{Email}'", request.Email);
                return Results.Unauthorized();
            }

            logger.LogInformation("Authentication successful for email '{Email}'", request.Email);
            // httpContextAccessor.HttpContext?.Response.Cookies.Append("token", response.Token, new CookieOptions
            // {
            //     HttpOnly = false,
            //     Secure = false,
            //     SameSite = SameSiteMode.Lax,
            //     Expires = response.ExpiresAt
            // });
            return Results.Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error during authentication for email '{Email}'", request.Email);
            return Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Authentication service error");
        }
    }
}