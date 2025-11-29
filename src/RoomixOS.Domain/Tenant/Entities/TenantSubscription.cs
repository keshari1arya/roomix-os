using RoomixOS.Domain.Common;
using RoomixOS.Domain.Tenant.Subscription.Entities;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Domain.Tenant.Entities;

/// <summary>
/// Tenant's subscription to a package
/// </summary>
public sealed class TenantSubscription : BaseTenantEntity
{
    /// <summary>
    /// Reference to the subscription package
    /// </summary>
    public Guid PackageId { get; set; }

    /// <summary>
    /// Current subscription status
    /// </summary>
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Trial;

    /// <summary>
    /// Subscription start date
    /// </summary>
    public DateTime StartDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Subscription end date (null for active subscriptions)
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Trial end date (for trial subscriptions)
    /// </summary>
    public DateTime? TrialEndDate { get; set; }

    /// <summary>
    /// Next billing date
    /// </summary>
    public DateTime? NextBillingDate { get; set; }

    /// <summary>
    /// Last successful payment date
    /// </summary>
    public DateTime? LastPaymentDate { get; set; }

    /// <summary>
    /// Monthly amount being charged
    /// </summary>
    public decimal MonthlyAmount { get; set; }

    /// <summary>
    /// Whether auto-renewal is enabled
    /// </summary>
    public bool IsAutoRenewEnabled { get; set; } = true;

    /// <summary>
    /// Payment method reference (external payment system)
    /// </summary>
    public string? PaymentMethodId { get; set; }

    /// <summary>
    /// Cancellation reason (when cancelled)
    /// </summary>
    public string? CancellationReason { get; set; }

    /// <summary>
    /// Cancellation date
    /// </summary>
    public DateTime? CancellationDate { get; set; }

    /// <summary>
    /// Package tier for the subscription
    /// </summary>
    public PackageTier PackageTier { get; set; }

    /// <summary>
    /// Whether this is a trial subscription
    /// </summary>
    public bool IsTrial { get; set; } = true;

    /// <summary>
    /// Billing information
    /// </summary>
    public string BillingFirstName { get; set; } = string.Empty;
    public string BillingLastName { get; set; } = string.Empty;
    public string BillingEmail { get; set; } = string.Empty;
    public string BillingAddress { get; set; } = string.Empty;
    public string BillingCity { get; set; } = string.Empty;
    public string BillingState { get; set; } = string.Empty;
    public string BillingCountry { get; set; } = string.Empty;
    public string BillingPostalCode { get; set; } = string.Empty;

    /// <summary>
    /// Check if subscription is currently active
    /// </summary>
    public bool IsActive => Status == SubscriptionStatus.Active ||
                           (Status == SubscriptionStatus.Trial && TrialEndDate.HasValue && TrialEndDate.Value > DateTime.UtcNow);

    /// <summary>
    /// Check if subscription is in trial period
    /// </summary>
    public bool IsInTrial => Status == SubscriptionStatus.Trial && TrialEndDate.HasValue && TrialEndDate.Value > DateTime.UtcNow;
}
