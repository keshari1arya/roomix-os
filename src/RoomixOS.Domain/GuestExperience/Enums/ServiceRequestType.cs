namespace RoomixOS.Domain.GuestExperience.Enums;

/// <summary>
/// Types of service requests available to guests
/// </summary>
public enum ServiceRequestType
{
    /// <summary>
    /// Housekeeping services (cleaning, maintenance, supplies)
    /// </summary>
    Housekeeping = 1,
    
    /// <summary>
    /// Concierge services (information, reservations, recommendations)
    /// </summary>
    Concierge = 2,
    
    /// <summary>
    /// Food and beverage services (room service, restaurant bookings)
    /// </summary>
    FoodBeverage = 3,
    
    /// <summary>
    /// Transportation services (taxi, shuttle, car rental)
    /// </summary>
    Transportation = 4,
    
    /// <summary>
    /// Spa and wellness services
    /// </summary>
    Spa = 5,
    
    /// <summary>
    /// Laundry services
    /// </summary>
    Laundry = 6,
    
    /// <summary>
    /// Technical support (WiFi, TV, room amenities)
    /// </summary>
    TechnicalSupport = 7,
    
    /// <summary>
    /// General maintenance and repairs
    /// </summary>
    Maintenance = 8,
    
    /// <summary>
    /// Special requests or other services
    /// </summary>
    Other = 9
}

