namespace RoomixOS.Domain.Maintenance.Enums;

/// <summary>
/// Represents the urgency level of a maintenance request
/// </summary>
public enum MaintenanceUrgency
{
    /// <summary>
    /// Immediate - requires instant attention (safety issues)
    /// </summary>
    Immediate = 1,

    /// <summary>
    /// Within 4 hours - should be handled within business hours
    /// </summary>
    Within4Hours = 2,

    /// <summary>
    /// Next day - can be scheduled for next business day
    /// </summary>
    NextDay = 3,

    /// <summary>
    /// Scheduled - can be planned for future date
    /// </summary>
    Scheduled = 4
}

