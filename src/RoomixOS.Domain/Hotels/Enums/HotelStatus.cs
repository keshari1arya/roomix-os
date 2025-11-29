namespace RoomixOS.Domain.Hotels.Enums;

/// <summary>
/// Represents the operational status of a hotel
/// </summary>
public enum HotelStatus
{
    /// <summary>
    /// Hotel is being set up, not ready for operations
    /// </summary>
    Draft = 0,
    
    /// <summary>
    /// Hotel setup complete, pending activation
    /// </summary>
    PendingActivation = 1,
    
    /// <summary>
    /// Hotel is active and operational
    /// </summary>
    Active = 2,
    
    /// <summary>
    /// Hotel temporarily closed for maintenance
    /// </summary>
    Maintenance = 3,
    
    /// <summary>
    /// Hotel temporarily suspended (operational issues)
    /// </summary>
    Suspended = 4,
    
    /// <summary>
    /// Hotel permanently closed
    /// </summary>
    Closed = 5
}
