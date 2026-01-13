using ExternalApiHub.Models;

namespace ExternalApiHub.Services.Auth;

public interface IAuthService
{
    Task<LoginResponse?> AuthenticateAsync(LoginRequest request);
}