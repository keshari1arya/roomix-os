namespace RoomixOS.Domain.Tenant.Enums;

/// <summary>
/// Represents the different stages of tenant registration and onboarding
/// </summary>
public enum TenantStatus
{
    /// <summary>
    /// Initial registration completed, pending setup
    /// </summary>
    PendingSetup = 0,
    
    /// <summary>
    /// Basic setup completed, subscription pending
    /// </summary>
    PendingSubscription = 1,
    
    /// <summary>
    /// Subscription active, pending hotel setup
    /// </summary>
    PendingHotels = 2,
    
    /// <summary>
    /// Hotels added, pending staff setup
    /// </summary>
    PendingStaff = 3,
    
    /// <summary>
    /// Fully operational and active
    /// </summary>
    Active = 4,
    
    /// <summary>
    /// Temporarily suspended (payment issues, etc.)
    /// </summary>
    Suspended = 5,
    
    /// <summary>
    /// Cancelled or terminated
    /// </summary>
    Cancelled = 6
}
