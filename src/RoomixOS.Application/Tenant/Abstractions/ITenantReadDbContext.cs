using Microsoft.EntityFrameworkCore;
using RoomixOS.Domain.Tenant.Entities;
using RoomixOS.Domain.Tenant.Subscription.Entities;
using RoomixOS.Application.Common.Abstractions;

namespace RoomixOS.Application.Tenant.Abstractions;

/// <summary>
/// Tenant module specific read-only database context interface
/// Provides IQueryable access to Tenant entities for read operations
/// </summary>
public interface ITenantReadDbContext : IBaseReadDbContext
{
    // Tenant entities
    IQueryable<Domain.Tenant.Entities.Tenant> Tenants { get; }

    // Subscription entities
    IQueryable<SubscriptionPackage> SubscriptionPackages { get; }
    IQueryable<TenantSubscription> TenantSubscriptions { get; }
    IQueryable<PackageFeature> PackageFeatures { get; }
}

