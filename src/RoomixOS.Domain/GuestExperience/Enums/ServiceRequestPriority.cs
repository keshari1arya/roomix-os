namespace RoomixOS.Domain.GuestExperience.Enums;

/// <summary>
/// Priority levels for service requests
/// </summary>
public enum ServiceRequestPriority
{
    /// <summary>
    /// Low priority - can be handled during normal business hours
    /// </summary>
    Low = 1,
    
    /// <summary>
    /// Normal priority - standard service request
    /// </summary>
    Normal = 2,
    
    /// <summary>
    /// High priority - requires prompt attention
    /// </summary>
    High = 3,
    
    /// <summary>
    /// Urgent priority - requires immediate attention
    /// </summary>
    Urgent = 4,
    
    /// <summary>
    /// Emergency priority - critical issue requiring immediate response
    /// </summary>
    Emergency = 5
}

