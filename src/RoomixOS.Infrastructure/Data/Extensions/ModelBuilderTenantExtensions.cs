using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using RoomixOS.Domain.Common;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.Infrastructure.Data.Configurations.Auth;

namespace RoomixOS.Infrastructure.Data.Extensions;

/// <summary>
/// Extension methods for ModelBuilder to apply tenant isolation query filters
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    /// Applies tenant isolation query filters to all tenant-aware entities.
    /// IMPORTANT: This method combines both tenant isolation AND soft delete filters
    /// since EF Core only allows one query filter per entity.
    /// </summary>
    /// <param name="modelBuilder">The ModelBuilder instance</param>
    /// <param name="dbContext">The RoomixDbContext instance for accessing CurrentTenantId</param>
    public static void ApplyQueryFilters(this ModelBuilder modelBuilder, RoomixDbContext dbContext)
    {
        // Apply combined tenant + soft delete filters to AuthUser (has nullable TenantId)
        modelBuilder.Entity<User>()
            .HasQueryFilter(u => u.TenantId == dbContext.CurrentTenantId && u.DeletedAt == null);

        // Automatically apply combined filters to all entities that inherit from BaseTenantEntity
        // except those that already have custom filters
        var entityTypesWithCustomFilters = new[] { typeof(User) };

        var tenantEntityTypes = modelBuilder.Model.GetEntityTypes()
            .Where(e => typeof(BaseTenantEntity).IsAssignableFrom(e.ClrType))
            .Where(e => !entityTypesWithCustomFilters.Contains(e.ClrType));

        foreach (var entityType in tenantEntityTypes)
        {
            // Create a combined lambda expression: entity => entity.TenantId == CurrentTenantId && entity.DeletedAt == null
            var parameter = Expression.Parameter(entityType.ClrType, "entity");

            // TenantId filter condition
            var tenantIdProperty = Expression.Property(parameter, nameof(BaseTenantEntity.TenantId));
            var tenantIdConstant = Expression.Property(Expression.Constant(dbContext), nameof(RoomixDbContext.CurrentTenantId));
            var tenantIdCondition = Expression.Equal(tenantIdProperty, tenantIdConstant);

            // Soft delete filter condition (DeletedAt == null)
            var deletedAtProperty = Expression.Property(parameter, nameof(BaseAuditableEntity.DeletedAt));
            var softDeleteCondition = Expression.Equal(deletedAtProperty, Expression.Constant(null, typeof(DateTime?)));

            // Combine both conditions with AND
            var combinedCondition = Expression.AndAlso(tenantIdCondition, softDeleteCondition);

            var lambda = Expression.Lambda(combinedCondition, parameter);

            // Apply the combined query filter
            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
        }
    }

    /// <summary>
    /// Applies all entity configurations from the Infrastructure assembly
    /// </summary>
    /// <param name="modelBuilder">The ModelBuilder instance</param>
    public static void ApplyEntityConfigurations(this ModelBuilder modelBuilder)
    {
        // Automatically discover and apply all IEntityTypeConfiguration<T> implementations
        // from the Infrastructure assembly - this is much cleaner and maintainable
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserConfiguration).Assembly);
    }
}