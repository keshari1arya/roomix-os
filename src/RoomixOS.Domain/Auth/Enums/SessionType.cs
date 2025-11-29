namespace RoomixOS.Domain.Auth.Enums;

/// <summary>
/// Enumeration for different types of sessions
/// </summary>
public enum SessionType
{
    /// <summary>
    /// Staff user session with JWT authentication
    /// </summary>
    Staff = 1,
    
    /// <summary>
    /// Guest session using PIN access
    /// </summary>
    GuestPin = 2,
    
    /// <summary>
    /// Guest session using QR code access
    /// </summary>
    GuestQRCode = 3,
    
    /// <summary>
    /// API session for external integrations
    /// </summary>
    ApiKey = 4,
    
    /// <summary>
    /// Temporary session for password reset
    /// </summary>
    PasswordReset = 5,
    
    /// <summary>
    /// Temporary session for email verification
    /// </summary>
    EmailVerification = 6
}
