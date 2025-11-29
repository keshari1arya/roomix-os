namespace RoomixOS.Domain.Transport.Enums;

/// <summary>
/// Status of a transport request
/// </summary>
public enum TransportStatus
{
    /// <summary>
    /// Request has been created and is awaiting confirmation
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Request has been assigned to a driver
    /// </summary>
    Assigned = 2,

    /// <summary>
    /// Transport is currently in progress
    /// </summary>
    InProgress = 3,

    /// <summary>
    /// Transport has been completed successfully
    /// </summary>
    Completed = 4,

    /// <summary>
    /// Request has been cancelled
    /// </summary>
    Cancelled = 5
}
