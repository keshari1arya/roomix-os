using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Auth.Entities;

/// <summary>
/// Role entity for role-based access control
/// </summary>
public sealed class Role : BaseAuditableEntity
{
    /// <summary>
    /// Role name (e.g., Admin, Manager, Staff)
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Role description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Optional Hotel ID for hotel-specific roles
    /// </summary>
    public Guid? HotelId { get; set; }

    /// <summary>
    /// Indicates if the role is active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Indicates if the role is a system role (cannot be deleted)
    /// </summary>
    public bool IsSystemRole { get; set; } = false;

    /// <summary>
    /// Department ID this role belongs to (nullable for hotel-level roles)
    /// </summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>
    /// Hierarchy level for role management (higher numbers = higher authority)
    /// 1000+ = System, 900-999 = Tenant, 800-899 = Hotel, 700-799 = Department Manager, 600-699 = Staff
    /// </summary>
    public int HierarchyLevel { get; set; } = 600;


    /// <summary>
    /// Priority level for role assignment and display ordering
    /// </summary>
    public int Priority { get; set; } = 0;

    // Navigation properties
    /// <summary>
    /// Users assigned to this role
    /// </summary>
    public ICollection<UserRole> UserRoles { get; set; } = [];

    /// <summary>
    /// Permissions assigned to this role
    /// </summary>
    public ICollection<RolePermission> RolePermissions { get; set; } = [];

    /// <summary>
    /// Department this role belongs to (null for hotel-level roles)
    /// </summary>
    public Department? Department { get; set; }
}
