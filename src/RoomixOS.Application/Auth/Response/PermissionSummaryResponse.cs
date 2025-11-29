namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response model for permission summary
/// </summary>
public sealed record PermissionSummaryResponse
{
    /// <summary>
    /// Permission ID
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Permission name
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Permission description
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Resource this permission applies to
    /// </summary>
    public required string Resource { get; init; }

    /// <summary>
    /// Action this permission allows
    /// </summary>
    public required string Action { get; init; }
}
