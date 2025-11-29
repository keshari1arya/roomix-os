using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Auth.Entities;

public sealed class Permission : BaseAuditableEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string Resource { get; set; }
    public required string Action { get; set; }

    // Navigation properties
    public ICollection<RolePermission> RolePermissions { get; set; } = [];
}
