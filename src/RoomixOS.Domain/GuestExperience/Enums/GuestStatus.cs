namespace RoomixOS.Domain.GuestExperience.Enums;

/// <summary>
/// Enumeration for guest status
/// </summary>
public enum GuestStatus
{
    /// <summary>
    /// Guest has been checked in
    /// </summary>
    CheckedIn = 1,
    
    /// <summary>
    /// Guest has checked out
    /// </summary>
    CheckedOut = 2,
    
    /// <summary>
    /// Guest is no-show
    /// </summary>
    NoShow = 3,
    
    /// <summary>
    /// Guest cancelled their reservation
    /// </summary>
    Cancelled = 4
}
