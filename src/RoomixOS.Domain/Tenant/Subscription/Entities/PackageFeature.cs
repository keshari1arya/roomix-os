using RoomixOS.Domain.Common;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Domain.Tenant.Subscription.Entities;

/// <summary>
/// Feature availability within a subscription package
/// </summary>
public sealed class PackageFeature : BaseAuditableEntity
{
    /// <summary>
    /// Reference to the subscription package
    /// </summary>
    public Guid PackageId { get; set; }

    /// <summary>
    /// Type of feature
    /// </summary>
    public FeatureType FeatureType { get; set; }

    /// <summary>
    /// Whether the feature is enabled for this package
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// Feature configuration (JSON for additional settings)
    /// </summary>
    public string? Configuration { get; set; }

    /// <summary>
    /// Navigation property to subscription package
    /// </summary>
    public SubscriptionPackage Package { get; set; } = null!;
}
