namespace RoomixOS.Domain.Hotels.Enums;

/// <summary>
/// Represents different amenities and features available in hotel rooms
/// Flags enum to allow multiple amenities per room
/// </summary>
[Flags]
public enum RoomAmenity
{
    /// <summary>
    /// No specific amenities
    /// </summary>
    None = 0,
    
    /// <summary>
    /// Air conditioning
    /// </summary>
    AirConditioning = 1 << 0,
    
    /// <summary>
    /// Wi-Fi internet access
    /// </summary>
    WiFi = 1 << 1,
    
    /// <summary>
    /// Television with cable/satellite
    /// </summary>
    Television = 1 << 2,
    
    /// <summary>
    /// Mini refrigerator/minibar
    /// </summary>
    Minibar = 1 << 3,
    
    /// <summary>
    /// Coffee/tea making facilities
    /// </summary>
    CoffeeMaker = 1 << 4,
    
    /// <summary>
    /// Hair dryer
    /// </summary>
    HairDryer = 1 << 5,
    
    /// <summary>
    /// Safe deposit box
    /// </summary>
    Safe = 1 << 6,
    
    /// <summary>
    /// Balcony or terrace
    /// </summary>
    Balcony = 1 << 7,
    
    /// <summary>
    /// Ocean or sea view
    /// </summary>
    SeaView = 1 << 8,
    
    /// <summary>
    /// Mountain view
    /// </summary>
    MountainView = 1 << 9,
    
    /// <summary>
    /// City view
    /// </summary>
    CityView = 1 << 10,
    
    /// <summary>
    /// Garden or courtyard view
    /// </summary>
    GardenView = 1 << 11,
    
    /// <summary>
    /// Bathtub (in addition to shower)
    /// </summary>
    Bathtub = 1 << 12,
    
    /// <summary>
    /// Jacuzzi or hot tub
    /// </summary>
    Jacuzzi = 1 << 13,
    
    /// <summary>
    /// Separate living area
    /// </summary>
    LivingArea = 1 << 14,
    
    /// <summary>
    /// Kitchen or kitchenette
    /// </summary>
    Kitchen = 1 << 15,
    
    /// <summary>
    /// Washing machine
    /// </summary>
    WashingMachine = 1 << 16,
    
    /// <summary>
    /// Fitness equipment
    /// </summary>
    Fitness = 1 << 17,
    
    /// <summary>
    /// Business desk and chair
    /// </summary>
    BusinessDesk = 1 << 18,
    
    /// <summary>
    /// High-speed internet (premium)
    /// </summary>
    HighSpeedInternet = 1 << 19,
    
    /// <summary>
    /// Room service 24/7
    /// </summary>
    RoomService24h = 1 << 20,
    
    /// <summary>
    /// Pet-friendly amenities
    /// </summary>
    PetFriendly = 1 << 21,
    
    /// <summary>
    /// Wheelchair accessible features
    /// </summary>
    WheelchairAccessible = 1 << 22,
    
    /// <summary>
    /// Sound-proof windows/rooms
    /// </summary>
    SoundProof = 1 << 23
}

