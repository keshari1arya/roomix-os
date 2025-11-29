namespace RoomixOS.Domain.Hotels.Enums;

/// <summary>
/// Represents different types/categories of hotel rooms
/// </summary>
public enum RoomType
{
    /// <summary>
    /// Standard room with basic amenities
    /// </summary>
    Standard = 0,
    
    /// <summary>
    /// Superior room with enhanced amenities
    /// </summary>
    Superior = 1,
    
    /// <summary>
    /// Deluxe room with premium amenities
    /// </summary>
    Deluxe = 2,
    
    /// <summary>
    /// Junior suite with separate seating area
    /// </summary>
    JuniorSuite = 3,
    
    /// <summary>
    /// Executive suite with separate bedroom and living room
    /// </summary>
    ExecutiveSuite = 4,
    
    /// <summary>
    /// Presidential suite with multiple rooms and premium amenities
    /// </summary>
    PresidentialSuite = 5,
    
    /// <summary>
    /// Penthouse with luxury amenities and exclusive access
    /// </summary>
    Penthouse = 6,
    
    /// <summary>
    /// Accessible room designed for guests with disabilities
    /// </summary>
    Accessible = 7,
    
    /// <summary>
    /// Family room designed for families with children
    /// </summary>
    Family = 8,
    
    /// <summary>
    /// Connecting rooms that can be opened between them
    /// </summary>
    Connecting = 9
}

