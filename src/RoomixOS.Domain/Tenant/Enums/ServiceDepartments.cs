namespace RoomixOS.Domain.Tenant.Enums;

/// <summary>
/// Flags enum representing the 7 core service departments available in RoomixOS
/// Hotels can enable/disable specific departments based on their subscription and operations
/// </summary>
[Flags]
public enum ServiceDepartments
{
    /// <summary>
    /// No services enabled
    /// </summary>
    None = 0,
    
    /// <summary>
    /// Restaurant services - Menu browsing, room service, table reservations
    /// </summary>
    Restaurant = 1 << 0, // 1
    
    /// <summary>
    /// Spa services - Treatment booking, therapist selection, wellness packages
    /// </summary>
    Spa = 1 << 1, // 2
    
    /// <summary>
    /// Transport services - Airport transfers, local transportation, car rentals
    /// </summary>
    Transport = 1 << 2, // 4
    
    /// <summary>
    /// Housekeeping services - Room cleaning, amenity restocking, maintenance requests
    /// </summary>
    Housekeeping = 1 << 3, // 8
    
    /// <summary>
    /// Maintenance services - Repair requests, preventive maintenance, safety issues
    /// </summary>
    Maintenance = 1 << 4, // 16
    
    /// <summary>
    /// Laundry services - Pickup/delivery, washing options, express service
    /// </summary>
    Laundry = 1 << 5, // 32
    
    /// <summary>
    /// Minibar services - Inventory tracking, custom setup, premium items
    /// </summary>
    Minibar = 1 << 6, // 64
    
    /// <summary>
    /// All services enabled (full suite)
    /// </summary>
    All = Restaurant | Spa | Transport | Housekeeping | Maintenance | Laundry | Minibar // 127
}
