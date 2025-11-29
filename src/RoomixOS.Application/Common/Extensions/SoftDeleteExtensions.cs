using Microsoft.EntityFrameworkCore;
using RoomixOS.Domain.Common;

namespace RoomixOS.Application.Common.Extensions;

/// <summary>
/// Extension methods for handling soft delete operations consistently
/// </summary>
public static class SoftDeleteExtensions
{
    /// <summary>
    /// Includes soft deleted records in the query
    /// This bypasses the global query filter for soft deleted entities
    /// </summary>
    /// <typeparam name="T">Entity type that inherits from BaseEntity</typeparam>
    /// <param name="query">The queryable to modify</param>
    /// <returns>Query that includes soft deleted records</returns>
    public static IQueryable<T> IncludeDeleted<T>(this IQueryable<T> query) where T : BaseTenantEntity
    {
        return query.IgnoreQueryFilters();
    }

    /// <summary>
    /// Filters to only show soft deleted records
    /// </summary>
    /// <typeparam name="T">Entity type that inherits from BaseEntity</typeparam>
    /// <param name="query">The queryable to modify</param>
    /// <returns>Query that only returns soft deleted records</returns>
    public static IQueryable<T> OnlyDeleted<T>(this IQueryable<T> query) where T : BaseTenantEntity
    {
        return query.IgnoreQueryFilters().Where(e => e.DeletedAt != null);
    }

    /// <summary>
    /// Soft deletes an entity by setting DeletedAt and DeletedBy properties
    /// </summary>
    /// <param name="entity">The entity to soft delete</param>
    /// <param name="deletedBy">The user performing the deletion</param>
    /// <param name="deletedAt">Optional deletion timestamp (defaults to UTC now)</param>
    public static void SoftDelete(this BaseTenantEntity entity, Guid deletedBy, DateTime? deletedAt = null)
    {
        entity.DeletedAt = deletedAt ?? DateTime.UtcNow;
        entity.DeletedBy = deletedBy;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = deletedBy;
    }

    /// <summary>
    /// Restores a soft deleted entity by clearing DeletedAt and DeletedBy properties
    /// </summary>
    /// <param name="entity">The entity to restore</param>
    /// <param name="restoredBy">The user performing the restoration</param>
    public static void Restore(this BaseTenantEntity entity, Guid restoredBy)
    {
        entity.DeletedAt = null;
        entity.DeletedBy = null;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = restoredBy;
    }
}
