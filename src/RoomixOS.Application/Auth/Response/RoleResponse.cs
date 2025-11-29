namespace RoomixOS.Application.Auth.Response;

public sealed record RoleResponse
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public Guid? HotelId { get; init; }

    // Department Information
    public Guid? DepartmentId { get; init; }
    public string? DepartmentName { get; init; }
    public string? DepartmentDisplayName { get; init; }
    public string? DepartmentCategory { get; init; }

    // Hierarchy Information
    public int HierarchyLevel { get; init; }
    public int Priority { get; init; }
    public List<string> ManageableRoleNames { get; init; } = [];

    // Status Information
    public required bool IsActive { get; init; }
    public bool IsSystemRole { get; init; }
    public bool IsHotelLevelRole { get; init; }
    public bool IsDepartmentRole { get; init; }
    public bool IsManagerRole { get; init; }

    // Audit Information
    public required DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }

    // Permissions
    public required List<PermissionResponse> Permissions { get; init; } = [];
}
