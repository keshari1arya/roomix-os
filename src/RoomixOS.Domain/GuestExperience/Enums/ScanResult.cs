namespace RoomixOS.Domain.GuestExperience.Enums;

/// <summary>
/// Result of a QR code scan attempt
/// </summary>
public enum ScanResult
{
    /// <summary>
    /// Scan was successful and session created
    /// </summary>
    Success = 1,
    
    /// <summary>
    /// QR code was not found or invalid
    /// </summary>
    InvalidQRCode = 2,
    
    /// <summary>
    /// QR code has expired
    /// </summary>
    ExpiredQRCode = 3,
    
    /// <summary>
    /// QR code is disabled
    /// </summary>
    DisabledQRCode = 4,
    
    /// <summary>
    /// Room is not occupied or guest not checked in
    /// </summary>
    RoomNotOccupied = 5,
    
    /// <summary>
    /// Guest has already checked out
    /// </summary>
    GuestCheckedOut = 6,
    
    /// <summary>
    /// Too many failed attempts - temporarily blocked
    /// </summary>
    RateLimited = 7,
    
    /// <summary>
    /// Security validation failed
    /// </summary>
    SecurityValidationFailed = 8,
    
    /// <summary>
    /// System error during scan processing
    /// </summary>
    SystemError = 9,
    
    /// <summary>
    /// Maintenance mode - service unavailable
    /// </summary>
    MaintenanceMode = 10
}
