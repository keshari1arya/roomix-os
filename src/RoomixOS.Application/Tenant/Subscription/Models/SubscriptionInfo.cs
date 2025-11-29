using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Tenant.Subscription.Models;

/// <summary>
/// Subscription information
/// </summary>
public record SubscriptionInfo
{
    public Guid SubscriptionId { get; init; }
    public Guid PackageId { get; init; }
    public string PackageName { get; init; } = string.Empty;
    public PackageTier Tier { get; init; }
    public SubscriptionStatus Status { get; init; }
    public decimal MonthlyAmount { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public DateTime? TrialEndDate { get; init; }
    public bool IsActive { get; init; }
    public bool IsInTrial { get; init; }
}
