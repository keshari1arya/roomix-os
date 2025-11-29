namespace RoomixOS.Domain.Restaurant.Enums;

/// <summary>
/// Defines the type of restaurant within a hotel
/// </summary>
public enum RestaurantType
{
    /// <summary>
    /// Main dining restaurant (primary restaurant)
    /// </summary>
    MainDining = 1,
    
    /// <summary>
    /// Specialty restaurant (themed or cuisine-specific)
    /// </summary>
    Specialty = 2,
    
    /// <summary>
    /// Room service only (no dine-in)
    /// </summary>
    RoomService = 3,
    
    /// <summary>
    /// Bar and lounge with food service
    /// </summary>
    BarAndLounge = 4,
    
    /// <summary>
    /// Cafe or coffee shop
    /// </summary>
    Cafe = 5,
    
    /// <summary>
    /// Buffet restaurant
    /// </summary>
    Buffet = 6
}