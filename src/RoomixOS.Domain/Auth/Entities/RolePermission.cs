using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Auth.Entities;

public sealed class RolePermission : BaseAuditableEntity
{
    public required Guid RoleId { get; set; }
    public required Guid PermissionId { get; set; }

    // Navigation properties
    public Role Role { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}
