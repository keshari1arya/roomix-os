namespace RoomixOS.Application.Auth.Response;

public sealed record LoginResponse
{
    public required string AccessToken { get; init; }
    public required string RefreshToken { get; init; }
    public required DateTime ExpiresAt { get; init; }
    public required string TokenType { get; init; } = "Bearer";
    public required UserResponse User { get; init; }
}
