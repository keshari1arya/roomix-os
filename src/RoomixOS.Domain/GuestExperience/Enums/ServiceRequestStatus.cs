namespace RoomixOS.Domain.GuestExperience.Enums;

/// <summary>
/// Status of a service request
/// </summary>
public enum ServiceRequestStatus
{
    /// <summary>
    /// Request has been submitted and is pending assignment
    /// </summary>
    Pending = 1,
    
    /// <summary>
    /// Request has been assigned to staff member
    /// </summary>
    Assigned = 2,
    
    /// <summary>
    /// Staff member is currently working on the request
    /// </summary>
    InProgress = 3,
    
    /// <summary>
    /// Request has been completed
    /// </summary>
    Completed = 4,
    
    /// <summary>
    /// Request has been cancelled by guest or staff
    /// </summary>
    Cancelled = 5,
    
    /// <summary>
    /// Request is on hold (waiting for external factors)
    /// </summary>
    OnHold = 6,
    
    /// <summary>
    /// Request requires additional information from guest
    /// </summary>
    RequiresInfo = 7
}

