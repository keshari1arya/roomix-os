using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Auth.Entities;

/// <summary>
/// Department entity representing hotel departments (global, not tenant-specific)
/// </summary>
public sealed class Department : BaseAuditableEntity
{
    /// <summary>
    /// Department name (unique identifier for code reference)
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable display name for the department
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Optional description of the department's function
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Department category (e.g., "Operational", "Administrative")
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Optional icon name for UI representation
    /// </summary>
    public string? Icon { get; set; }

    /// <summary>
    /// Optional color code for UI representation
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// Indicates if this department is currently active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Indicates if this is an operational department (vs. administrative)
    /// </summary>
    public bool IsOperationalDepartment { get; set; }

    /// <summary>
    /// Indicates if this department requires special permissions for access
    /// </summary>
    public bool RequiresSpecialPermissions { get; set; }

    /// <summary>
    /// Display order for UI sorting
    /// </summary>
    public int DisplayOrder { get; set; }

    // Navigation properties
    /// <summary>
    /// Roles that belong to this department
    /// </summary>
    public ICollection<Role> Roles { get; set; } = [];
}
