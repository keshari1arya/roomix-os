using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Domain.Common;

/// <summary>
/// Base entity class with audit fields and tenant isolation support
/// </summary>
public abstract class BaseTenantEntity : BaseAuditableEntity
{
    /// <summary>
    /// Tenant ID for multi-tenancy isolation
    /// </summary>
    public Guid TenantId { get; set; }

}
