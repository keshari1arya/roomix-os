namespace RoomixOS.Application.Auth.Response;

/// <summary>
/// Response model for role details
/// </summary>
public sealed record RoleDetailResponse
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
    /// Hotel ID if this is a hotel-specific role
    /// </summary>
    public Guid? HotelId { get; init; }

    /// <summary>
    /// Hotel name if this is a hotel-specific role
    /// </summary>
    public string? HotelName { get; init; }

    /// <summary>
    /// Department ID if this role belongs to a department
    /// </summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>
    /// Department name if this role belongs to a department
    /// </summary>
    public string? DepartmentName { get; init; }

    /// <summary>
    /// Department display name if this role belongs to a department
    /// </summary>
    public string? DepartmentDisplayName { get; init; }

    /// <summary>
    /// Department category (Administrative/Operational)
    /// </summary>
    public string? DepartmentCategory { get; init; }

    /// <summary>
    /// Hierarchy level for management capabilities
    /// </summary>
    public int HierarchyLevel { get; init; }

    /// <summary>
    /// Priority level for sorting and display
    /// </summary>
    public int Priority { get; init; }

    /// <summary>
    /// List of role IDs that this role can manage
    /// </summary>

    /// <summary>
    /// List of roles that this role can manage (detailed information)
    /// </summary>
    public List<RoleSummaryResponse> ManageableRoles { get; init; } = [];

    /// <summary>
    /// List of roles that can manage this role
    /// </summary>
    public List<RoleSummaryResponse> ManagedByRoles { get; init; } = [];

    /// <summary>
    /// Whether the role is active
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Whether this is a system role (cannot be deleted)
    /// </summary>
    public bool IsSystemRole { get; init; }

    /// <summary>
    /// Whether this is a hotel-level role (no department)
    /// </summary>
    public bool IsHotelLevelRole { get; init; }

    /// <summary>
    /// Whether this is a department-specific role
    /// </summary>
    public bool IsDepartmentRole { get; init; }

    /// <summary>
    /// Whether this is a management/supervisor role
    /// </summary>
    public bool IsManagerRole { get; init; }

    /// <summary>
    /// Number of users with this role
    /// </summary>
    public int UserCount { get; init; }

    /// <summary>
    /// List of permissions assigned to this role
    /// </summary>
    public List<PermissionSummaryResponse> Permissions { get; init; } = [];

    /// <summary>
    /// Creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Last update timestamp
    /// </summary>
    public DateTime? UpdatedAt { get; init; }
}
