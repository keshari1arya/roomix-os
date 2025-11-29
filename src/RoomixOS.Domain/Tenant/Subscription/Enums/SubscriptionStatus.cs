namespace RoomixOS.Domain.Tenant.Subscription.Enums;

/// <summary>
/// Subscription status enumeration
/// </summary>
public enum SubscriptionStatus
{
    /// <summary>
    /// Trial period subscription (default 30 days)
    /// </summary>
    Trial = 0,
    
    /// <summary>
    /// Active paid subscription
    /// </summary>
    Active = 1,
    
    /// <summary>
    /// Suspended due to non-payment or violation
    /// </summary>
    Suspended = 2,
    
    /// <summary>
    /// Cancelled by user or admin
    /// </summary>
    Cancelled = 3,
    
    /// <summary>
    /// Payment failed, pending retry
    /// </summary>
    PaymentFailed = 4,
    
    /// <summary>
    /// Expired subscription
    /// </summary>
    Expired = 5
}
