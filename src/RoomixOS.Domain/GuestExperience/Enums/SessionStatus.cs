namespace RoomixOS.Domain.GuestExperience.Enums;

/// <summary>
/// Status of a guest session
/// </summary>
public enum SessionStatus
{
    /// <summary>
    /// Session is active and can be used
    /// </summary>
    Active = 1,
    
    /// <summary>
    /// Session has expired naturally
    /// </summary>
    Expired = 2,
    
    /// <summary>
    /// Session was terminated by admin or system
    /// </summary>
    Terminated = 3,
    
    /// <summary>
    /// Session is temporarily suspended
    /// </summary>
    Suspended = 4,
    
    /// <summary>
    /// Session is inactive (not yet activated)
    /// </summary>
    Inactive = 5
}
