namespace RoomixOS.Domain.Maintenance.Enums;

/// <summary>
/// Represents the current status of a maintenance request
/// </summary>
public enum MaintenanceStatus
{
    /// <summary>
    /// Request created and pending staff assignment
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Request assigned to staff member
    /// </summary>
    Assigned = 2,

    /// <summary>
    /// Staff member actively working on request
    /// </summary>
    InProgress = 3,

    /// <summary>
    /// Request completed successfully
    /// </summary>
    Completed = 4,

    /// <summary>
    /// Request cancelled
    /// </summary>
    Cancelled = 5,

    /// <summary>
    /// Request escalated to supervisor/manager
    /// </summary>
    Escalated = 6
}

