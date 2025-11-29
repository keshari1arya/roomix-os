using RoomixOS.Application.Tenant.Subscription.Response;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.TestHelpers.Builders;

/// <summary>
/// Test data builder for creating FeatureCheckResponse objects with valid defaults
/// </summary>
public class FeatureCheckResponseBuilder
{
    private FeatureType _feature = FeatureType.BasicAnalytics;
    private bool _isEnabled = true;

    public FeatureCheckResponseBuilder WithFeature(FeatureType feature)
    {
        _feature = feature;
        return this;
    }

    public FeatureCheckResponseBuilder WithIsEnabled(bool isEnabled)
    {
        _isEnabled = isEnabled;
        return this;
    }

    public FeatureCheckResponse Build()
    {
        return new FeatureCheckResponse
        {
            Feature = _feature,
            IsEnabled = _isEnabled
        };
    }

    /// <summary>
    /// Creates an enabled basic analytics feature check
    /// </summary>
    public static FeatureCheckResponse BasicAnalyticsEnabled() =>
        new FeatureCheckResponseBuilder()
            .WithFeature(FeatureType.BasicAnalytics)
            .WithIsEnabled(true)
            .Build();

    /// <summary>
    /// Creates a disabled advanced analytics feature check
    /// </summary>
    public static FeatureCheckResponse AdvancedAnalyticsDisabled() =>
        new FeatureCheckResponseBuilder()
            .WithFeature(FeatureType.AdvancedAnalytics)
            .WithIsEnabled(false)
            .Build();

    /// <summary>
    /// Creates an enabled restaurant services feature check
    /// </summary>
    public static FeatureCheckResponse RestaurantServicesEnabled() =>
        new FeatureCheckResponseBuilder()
            .WithFeature(FeatureType.RestaurantServices)
            .WithIsEnabled(true)
            .Build();

    /// <summary>
    /// Creates an enabled spa services feature check
    /// </summary>
    public static FeatureCheckResponse SpaServicesEnabled() =>
        new FeatureCheckResponseBuilder()
            .WithFeature(FeatureType.SpaServices)
            .WithIsEnabled(true)
            .Build();

    /// <summary>
    /// Creates a list of enabled basic features
    /// </summary>
    public static List<FeatureCheckResponse> BasicFeatures() =>
        new List<FeatureCheckResponse>
        {
            BasicAnalyticsEnabled(),
            RestaurantServicesEnabled()
        };

    /// <summary>
    /// Creates a list of premium features
    /// </summary>
    public static List<FeatureCheckResponse> PremiumFeatures() =>
        new List<FeatureCheckResponse>
        {
            new FeatureCheckResponseBuilder().WithFeature(FeatureType.AdvancedAnalytics).WithIsEnabled(true).Build(),
            new FeatureCheckResponseBuilder().WithFeature(FeatureType.ApiAccess).WithIsEnabled(true).Build(),
            new FeatureCheckResponseBuilder().WithFeature(FeatureType.PrioritySupport).WithIsEnabled(true).Build()
        };
}
