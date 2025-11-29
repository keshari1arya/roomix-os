namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response model for role summary (used in lists)
/// </summary>
public sealed record RoleSummaryResponse
{
    /// <summary>
    /// Role ID
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Role name
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Role description
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Hotel name if this is a hotel-specific role
    /// </summary>
    public string? HotelName { get; init; }

    /// <summary>
    /// Department info
    /// </summary>
    public Guid? DepartmentId { get; init; }
    public string? DepartmentName { get; init; }
    public string? DepartmentDisplayName { get; init; }

    /// <summary>
    /// Hierarchy info
    /// </summary>
    public int HierarchyLevel { get; init; }
    public int Priority { get; init; }

    /// <summary>
    /// Whether the role is active
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Whether this is a system role
    /// </summary>
    public bool IsSystemRole { get; init; }

    /// <summary>
    /// Number of users with this role
    /// </summary>
    public int UserCount { get; init; }

    /// <summary>
    /// Number of permissions assigned to this role
    /// </summary>
    public int PermissionCount { get; init; }

    /// <summary>
    /// Creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; init; }
}
