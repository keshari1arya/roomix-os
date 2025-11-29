namespace RoomixOS.Domain.Housekeeping.Enums;

/// <summary>
/// Represents the urgency level for maintenance requests
/// </summary>
public enum UrgencyLevel
{
    /// <summary>
    /// Requires immediate attention (within 1 hour)
    /// </summary>
    Immediate = 1,

    /// <summary>
    /// Should be handled within 4 hours
    /// </summary>
    Within4Hours = 2,

    /// <summary>
    /// Can be handled next business day
    /// </summary>
    NextDay = 3
}

