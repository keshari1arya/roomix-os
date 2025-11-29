using RoomixOS.Application.Tenant.Subscription.Models;
using RoomixOS.Application.Tenant.Subscription.Response;
using RoomixOS.Domain.Tenant.Entities;
using RoomixOS.Domain.Tenant.Subscription.Entities;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Tenant.Subscription.Extensions;

/// <summary>
/// Mapping extensions for subscription module
/// </summary>
public static class SubscriptionMappingExtensions
{
    /// <summary>
    /// Maps SubscriptionInfo to TenantSubscriptionResponse
    /// </summary>
    public static TenantSubscriptionResponse ToTenantSubscriptionResponse(this SubscriptionInfo subscription)
    {
        return new TenantSubscriptionResponse
        {
            Id = subscription.SubscriptionId,
            PackageId = subscription.PackageId,
            PackageName = subscription.PackageName,
            Tier = subscription.Tier,
            Status = subscription.Status,
            MonthlyAmount = subscription.MonthlyAmount,
            StartDate = subscription.StartDate,
            EndDate = subscription.EndDate,
            TrialEndDate = subscription.TrialEndDate,
            IsActive = subscription.IsActive,
            IsInTrial = subscription.IsInTrial
        };
    }

    /// <summary>
    /// Maps FeatureType to FeatureCheckResponse
    /// </summary>
    public static FeatureCheckResponse ToFeatureCheckResponse(this FeatureType feature, bool isEnabled)
    {
        return new FeatureCheckResponse
        {
            Feature = feature,
            IsEnabled = isEnabled
        };
    }

    /// <summary>
    /// Maps collection of FeatureTypes to FeatureCheckResponse list
    /// </summary>
    public static List<FeatureCheckResponse> ToFeatureCheckResponseList(this IEnumerable<FeatureType> features)
    {
        return features.Select(feature => feature.ToFeatureCheckResponse(true)).ToList();
    }

    /// <summary>
    /// Maps TenantSubscription to TenantSubscriptionResponse
    /// </summary>
    public static TenantSubscriptionResponse ToTenantSubscriptionResponse(this TenantSubscription subscription, SubscriptionPackage package)
    {
        return new TenantSubscriptionResponse
        {
            Id = subscription.Id,
            PackageId = subscription.PackageId,
            PackageName = package.Name,
            Tier = package.Tier,
            Status = subscription.Status,
            MonthlyAmount = subscription.MonthlyAmount,
            StartDate = subscription.StartDate,
            EndDate = subscription.EndDate,
            TrialEndDate = subscription.TrialEndDate,
            NextBillingDate = subscription.NextBillingDate,
            IsActive = subscription.IsActive,
            IsInTrial = subscription.IsInTrial,
            IsAutoRenewEnabled = subscription.IsAutoRenewEnabled
        };
    }

    /// <summary>
    /// Maps SubscriptionPackage to PackageResponse
    /// </summary>
    public static PackageResponse ToPackageResponse(this SubscriptionPackage package)
    {
        return new PackageResponse
        {
            Id = package.Id,
            Name = package.Name,
            Tier = package.Tier,
            MonthlyPrice = package.MonthlyPrice,
            Description = package.Description,
            IsActive = package.IsActive,
            IsDefault = package.IsDefault,
            Features = package.PackageFeatures
                .Where(pf => pf.IsEnabled)
                .Select(pf => pf.FeatureType)
                .ToList()
        };
    }
}
