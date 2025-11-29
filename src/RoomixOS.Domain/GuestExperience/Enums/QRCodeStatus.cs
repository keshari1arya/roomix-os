namespace RoomixOS.Domain.GuestExperience.Enums;

/// <summary>
/// Status of a QR code
/// </summary>
public enum QRCodeStatus
{
    /// <summary>
    /// QR code is pending activation for a new room
    /// </summary>
    Pending = 1,
    
    /// <summary>
    /// QR code is active and can be scanned
    /// </summary>
    Active = 2,
    
    /// <summary>
    /// QR code has been disabled by admin
    /// </summary>
    Disabled = 3
}
