using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using RoomixOS.Application.Abstractions;
using RoomixOS.Domain.Common;

namespace RoomixOS.Infrastructure.Data.Extensions;

/// <summary>
/// Extension methods for ChangeTracker to handle audit field updates
/// </summary>
public static class ChangeTrackerAuditExtensions
{
    /// <summary>
    /// Updates audit fields (CreatedAt, UpdatedAt, CreatedBy, UpdatedBy, TenantId) for all auditable entities
    /// </summary>
    /// <param name="changeTracker">The ChangeTracker instance</param>
    /// <param name="userId">The ID of the current user making the changes</param>
    /// <param name="tenantId">The ID of the current tenant context</param>
    public static void UpdateAuditFields(this ChangeTracker changeTracker, Guid userId, Guid tenantId)
    {
        // Handle all entities that inherit from BaseAuditableEntity
        var auditableEntries = changeTracker.Entries<BaseAuditableEntity>()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        var currentUserId = userId;
        var currentTime = DateTime.UtcNow;

        foreach (var entry in auditableEntries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = currentTime;
                entry.Entity.CreatedBy = currentUserId;

                // If this is a tenant entity, ensure TenantId is set
                if (entry.Entity is BaseTenantEntity tenantEntity && tenantEntity.TenantId == Guid.Empty)
                {
                    tenantEntity.TenantId = tenantId;
                }
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = currentTime;
                entry.Entity.UpdatedBy = currentUserId;
            }
        }
    }
}