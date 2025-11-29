using RoomixOS.Application.Tenant.Subscription.Response;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.TestHelpers.Builders;

/// <summary>
/// Test data builder for creating TenantSubscriptionResponse objects with valid defaults
/// </summary>
public class TenantSubscriptionResponseBuilder
{
    private Guid _id = Guid.NewGuid();
    private Guid _packageId = Guid.NewGuid();
    private string _packageName = "Professional";
    private PackageTier _tier = PackageTier.Professional;
    private SubscriptionStatus _status = SubscriptionStatus.Active;
    private decimal _monthlyAmount = 99.0m;
    private DateTime _startDate = DateTime.UtcNow.AddDays(-30);
    private DateTime? _endDate = null;
    private DateTime? _trialEndDate = null;
    private DateTime? _nextBillingDate = DateTime.UtcNow.AddDays(30);
    private bool _isActive = true;
    private bool _isInTrial = false;
    private bool _isAutoRenewEnabled = true;

    public TenantSubscriptionResponseBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public TenantSubscriptionResponseBuilder WithPackageId(Guid packageId)
    {
        _packageId = packageId;
        return this;
    }

    public TenantSubscriptionResponseBuilder WithPackageName(string packageName)
    {
        _packageName = packageName;
        return this;
    }

    public TenantSubscriptionResponseBuilder WithTier(PackageTier tier)
    {
        _tier = tier;
        return this;
    }

    public TenantSubscriptionResponseBuilder WithStatus(SubscriptionStatus status)
    {
        _status = status;
        return this;
    }

    public TenantSubscriptionResponseBuilder WithMonthlyAmount(decimal monthlyAmount)
    {
        _monthlyAmount = monthlyAmount;
        return this;
    }

    public TenantSubscriptionResponseBuilder WithStartDate(DateTime startDate)
    {
        _startDate = startDate;
        return this;
    }

    public TenantSubscriptionResponseBuilder WithEndDate(DateTime? endDate)
    {
        _endDate = endDate;
        return this;
    }

    public TenantSubscriptionResponseBuilder WithTrialEndDate(DateTime? trialEndDate)
    {
        _trialEndDate = trialEndDate;
        return this;
    }

    public TenantSubscriptionResponseBuilder WithNextBillingDate(DateTime? nextBillingDate)
    {
        _nextBillingDate = nextBillingDate;
        return this;
    }

    public TenantSubscriptionResponseBuilder WithIsActive(bool isActive)
    {
        _isActive = isActive;
        return this;
    }

    public TenantSubscriptionResponseBuilder WithIsInTrial(bool isInTrial)
    {
        _isInTrial = isInTrial;
        return this;
    }

    public TenantSubscriptionResponseBuilder WithIsAutoRenewEnabled(bool isAutoRenewEnabled)
    {
        _isAutoRenewEnabled = isAutoRenewEnabled;
        return this;
    }

    public TenantSubscriptionResponse Build()
    {
        return new TenantSubscriptionResponse
        {
            Id = _id,
            PackageId = _packageId,
            PackageName = _packageName,
            Tier = _tier,
            Status = _status,
            MonthlyAmount = _monthlyAmount,
            StartDate = _startDate,
            EndDate = _endDate,
            TrialEndDate = _trialEndDate,
            NextBillingDate = _nextBillingDate,
            IsActive = _isActive,
            IsInTrial = _isInTrial,
            IsAutoRenewEnabled = _isAutoRenewEnabled
        };
    }

    /// <summary>
    /// Creates a trial subscription
    /// </summary>
    public static TenantSubscriptionResponse TrialSubscription() =>
        new TenantSubscriptionResponseBuilder()
            .WithPackageName("Professional Trial")
            .WithTier(PackageTier.Professional)
            .WithStatus(SubscriptionStatus.Trial)
            .WithMonthlyAmount(0.0m)
            .WithTrialEndDate(DateTime.UtcNow.AddDays(7))
            .WithIsInTrial(true)
            .Build();

    /// <summary>
    /// Creates an active subscription
    /// </summary>
    public static TenantSubscriptionResponse ActiveSubscription() =>
        new TenantSubscriptionResponseBuilder()
            .WithPackageName("Professional")
            .WithTier(PackageTier.Professional)
            .WithStatus(SubscriptionStatus.Active)
            .WithMonthlyAmount(99.0m)
            .WithIsActive(true)
            .WithIsInTrial(false)
            .Build();

    /// <summary>
    /// Creates a cancelled subscription
    /// </summary>
    public static TenantSubscriptionResponse CancelledSubscription() =>
        new TenantSubscriptionResponseBuilder()
            .WithPackageName("Professional")
            .WithTier(PackageTier.Professional)
            .WithStatus(SubscriptionStatus.Cancelled)
            .WithEndDate(DateTime.UtcNow.AddDays(-1))
            .WithIsActive(false)
            .WithIsAutoRenewEnabled(false)
            .Build();
}
