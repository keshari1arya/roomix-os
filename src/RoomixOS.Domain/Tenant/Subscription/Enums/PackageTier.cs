namespace RoomixOS.Domain.Tenant.Subscription.Enums;

/// <summary>
/// Package tier enumeration for subscription levels
/// </summary>
public enum PackageTier
{
    /// <summary>
    /// Starter package ($49/month) - Small independent hotels
    /// </summary>
    Starter = 0,
    
    /// <summary>
    /// Professional package ($99/month) - Mid-scale hotels and small chains
    /// </summary>
    Professional = 1,
    
    /// <summary>
    /// Enterprise package ($199/month) - Large hotels and hotel chains
    /// </summary>
    Enterprise = 2,
    
    /// <summary>
    /// Premium package ($299/month) - International chains and luxury properties
    /// </summary>
    Premium = 3
}
