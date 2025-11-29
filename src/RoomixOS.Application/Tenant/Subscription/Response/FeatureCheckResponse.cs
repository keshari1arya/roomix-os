using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Tenant.Subscription.Response;

/// <summary>
/// Feature check response
/// </summary>
public sealed record FeatureCheckResponse
{
    public FeatureType Feature { get; init; }
    public bool IsEnabled { get; init; }
    public string DisplayName => GetDisplayName(Feature);
    public string Description => GetDescription(Feature);

    private static string GetDisplayName(FeatureType feature) => feature switch
    {
        FeatureType.RestaurantServices => "Restaurant Services",
        FeatureType.SpaServices => "Spa Services",
        FeatureType.TransportServices => "Transport Services",
        FeatureType.HousekeepingServices => "Housekeeping Services",
        FeatureType.MaintenanceServices => "Maintenance Services",
        FeatureType.LaundryServices => "Laundry Services",
        FeatureType.MinibarServices => "Minibar Services",
        FeatureType.BasicStaffManagement => "Basic Staff Management",
        FeatureType.AdvancedStaffManagement => "Advanced Staff Management",
        FeatureType.MultiHotelManagement => "Multi-Hotel Management",
        FeatureType.BasicAnalytics => "Basic Analytics",
        FeatureType.AdvancedAnalytics => "Advanced Analytics",
        FeatureType.ApiAccess => "API Access",
        FeatureType.PremiumAudioAlerts => "Premium Audio Alerts",
        FeatureType.WhiteLabelBranding => "White Label Branding",
        FeatureType.PrioritySupport => "Priority Support",
        _ => feature.ToString()
    };

    private static string GetDescription(FeatureType feature) => feature switch
    {
        FeatureType.RestaurantServices => "Digital menu, ordering, and restaurant management",
        FeatureType.SpaServices => "Spa booking, treatment management, and therapist scheduling",
        FeatureType.TransportServices => "Transport booking, airport transfers, and car rental",
        FeatureType.HousekeepingServices => "Room cleaning requests and housekeeping management",
        FeatureType.MaintenanceServices => "Maintenance requests and equipment management",
        FeatureType.LaundryServices => "Laundry pickup, delivery, and service management",
        FeatureType.MinibarServices => "Minibar inventory and consumption tracking",
        FeatureType.BasicStaffManagement => "Basic staff user management and permissions",
        FeatureType.AdvancedStaffManagement => "Advanced scheduling, analytics, and performance tracking",
        FeatureType.MultiHotelManagement => "Manage multiple properties from a single dashboard",
        FeatureType.BasicAnalytics => "Basic reporting and performance metrics",
        FeatureType.AdvancedAnalytics => "Advanced analytics, forecasting, and insights",
        FeatureType.ApiAccess => "REST API access for custom integrations",
        FeatureType.PremiumAudioAlerts => "Custom audio alerts and professional chimes",
        FeatureType.WhiteLabelBranding => "Custom branding and white-label options",
        FeatureType.PrioritySupport => "Priority customer support with faster response times",
        _ => feature.ToString()
    };
}
