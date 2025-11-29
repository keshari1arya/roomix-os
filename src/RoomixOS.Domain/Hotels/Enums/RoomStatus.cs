namespace RoomixOS.Domain.Hotels.Enums;

/// <summary>
/// Represents the current operational status of a hotel room
/// </summary>
public enum RoomStatus
{
    /// <summary>
    /// Room is available for booking and occupancy
    /// </summary>
    Available = 0,
    
    /// <summary>
    /// Room is currently occupied by guests
    /// </summary>
    Occupied = 1,
    
    /// <summary>
    /// Room is dirty and needs cleaning
    /// </summary>
    Dirty = 2,
    
    /// <summary>
    /// Room is being cleaned by housekeeping
    /// </summary>
    Cleaning = 3,
    
    /// <summary>
    /// Room is clean and ready for next guest
    /// </summary>
    Clean = 4,
    
    /// <summary>
    /// Room is under maintenance or repair
    /// </summary>
    Maintenance = 5,
    
    /// <summary>
    /// Room is temporarily out of order
    /// </summary>
    OutOfOrder = 6,
    
    /// <summary>
    /// Room is permanently decommissioned
    /// </summary>
    Decommissioned = 7
}

