namespace ExternalApiHub.Models;

public record LoginRequest
{
    public string? Email { get; init; }
    public string? Password { get; init; }
}

public record LoginResponse
{
    public string? Token { get; init; }
    public DateTime ExpiresAt { get; init; }
    public string? TokenType { get; init; } = "Bearer";
}