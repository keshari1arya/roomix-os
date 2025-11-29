namespace RoomixOS.Domain.Maintenance.Enums;

/// <summary>
/// Represents the priority level of a maintenance request
/// </summary>
public enum MaintenancePriority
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
    /// Urgent priority - requires immediate attention
    /// </summary>
    Urgent = 4,

    /// <summary>
    /// Critical priority - safety or habitability issue
    /// </summary>
    Critical = 5
}

