using RoomixOS.Domain.Common;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Domain.Tenant.Subscription.Entities;

/// <summary>
/// Subscription package definition with features
/// </summary>
public sealed class SubscriptionPackage : BaseAuditableEntity
{
    /// <summary>
    /// Package name (Starter, Professional, Enterprise, Premium)
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Package tier level
    /// </summary>
    public PackageTier Tier { get; set; }

    /// <summary>
    /// Monthly price in USD
    /// </summary>
    public decimal MonthlyPrice { get; set; }

    /// <summary>
    /// Package description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Whether the package is active and available for new subscriptions
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Whether this is the default package for new tenants
    /// </summary>
    public bool IsDefault { get; set; } = false;

    /// <summary>
    /// Package features
    /// </summary>
    public ICollection<PackageFeature> PackageFeatures { get; set; } = [];
}
