using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Tenant.Subscription.Response;

/// <summary>
/// Tenant subscription response
/// </summary>
public sealed record TenantSubscriptionResponse
{
    public Guid Id { get; init; }

    public Guid PackageId { get; init; }

    public string PackageName { get; init; } = string.Empty;

    public PackageTier Tier { get; init; }

    public SubscriptionStatus Status { get; init; }

    public decimal MonthlyAmount { get; init; }

    public DateTime StartDate { get; init; }

    public DateTime? EndDate { get; init; }

    public DateTime? TrialEndDate { get; init; }

    public DateTime? NextBillingDate { get; init; }

    public bool IsActive { get; init; }

    public bool IsInTrial { get; init; }

    public bool IsAutoRenewEnabled { get; init; }
}
