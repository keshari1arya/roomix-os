namespace RoomixOS.Domain.Housekeeping.Enums;

/// <summary>
/// Represents the priority level of a housekeeping request
/// </summary>
public enum RequestPriority
{
    /// <summary>
    /// Low priority - can be handled during regular schedule
    /// </summary>
    Low = 1,

    /// <summary>
    /// Normal priority - standard request
    /// </summary>
    Normal = 2,

    /// <summary>
    /// High priority - should be handled soon
    /// </summary>
    High = 3,

    /// <summary>
    /// Emergency priority - requires immediate attention
    /// </summary>
    Emergency = 4
}

