namespace RoomixOS.Domain.Tenant.Subscription.Enums;

/// <summary>
/// Feature types available in different subscription packages
/// </summary>
public enum FeatureType
{
    // Core Service Departments
    RestaurantServices = 100,
    SpaServices = 101,
    TransportServices = 102,
    HousekeepingServices = 103,
    MaintenanceServices = 104,
    LaundryServices = 105,
    MinibarServices = 106,
    
    // Staff Management Features
    BasicStaffManagement = 200,
    AdvancedStaffManagement = 201,
    StaffPerformanceAnalytics = 202,
    StaffScheduling = 203,
    
    // Analytics & Reporting
    BasicAnalytics = 300,
    AdvancedAnalytics = 301,
    PredictiveAnalytics = 302,
    CustomReporting = 303,
    
    // Multi-Hotel Features
    MultiHotelManagement = 400,
    CentralizedReporting = 401,
    
    // Integration & API
    ApiAccess = 500,
    ThirdPartyIntegrations = 501,
    CustomIntegrations = 502,
    
    // Audio & Notifications
    BasicAudioAlerts = 600,
    PremiumAudioAlerts = 601,
    CustomAudioAlerts = 602,
    
    // Branding & Customization
    BasicBranding = 700,
    WhiteLabelBranding = 701,
    CustomBranding = 702,
    
    // Support & Services
    EmailSupport = 800,
    ChatSupport = 801,
    PhoneSupport = 802,
    PrioritySupport = 803,
    DedicatedAccountManager = 804
}
