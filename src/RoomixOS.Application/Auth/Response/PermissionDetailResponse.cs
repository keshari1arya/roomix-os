namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response model for permission details
/// </summary>
public sealed record PermissionDetailResponse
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

    /// <summary>
    /// Number of roles that have this permission
    /// </summary>
    public int RoleCount { get; init; }

    /// <summary>
    /// Full permission string (Resource.Action format)
    /// </summary>
    public string PermissionString => $"{Resource}.{Action}";

    /// <summary>
    /// Creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Last update timestamp
    /// </summary>
    public DateTime? UpdatedAt { get; init; }
}

