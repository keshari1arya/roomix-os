using Microsoft.EntityFrameworkCore;
using RoomixOS.Domain.Tenant.Entities;
using RoomixOS.Domain.Tenant.Subscription.Entities;
using RoomixOS.Application.Common.Abstractions;

namespace RoomixOS.Application.Tenant.Abstractions;

/// <summary>
/// Tenant module specific write database context interface
/// Provides DbSet access to Tenant entities for write operations
/// </summary>
public interface ITenantWriteDbContext : IBaseWriteDbContext
{
    // Tenant entities
    DbSet<Domain.Tenant.Entities.Tenant> Tenants { get; }

    // Subscription entities
    DbSet<SubscriptionPackage> SubscriptionPackages { get; }
    DbSet<TenantSubscription> TenantSubscriptions { get; }
    DbSet<PackageFeature> PackageFeatures { get; }
}

