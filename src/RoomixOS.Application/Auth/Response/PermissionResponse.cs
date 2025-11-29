namespace RoomixOS.Application.Auth.Response;

public sealed record PermissionResponse
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required string Resource { get; init; }
    public required string Action { get; init; }
    public required DateTime CreatedAt { get; init; }
}
