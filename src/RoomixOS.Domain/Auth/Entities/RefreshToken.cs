using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Auth.Entities;

/// <summary>
/// Refresh token entity for JWT token refresh mechanism
/// </summary>
public class RefreshToken : BaseTenantEntity
{
    /// <summary>
    /// User ID who owns this refresh token
    /// </summary>
    public Guid UserId { get; set; }
    
    /// <summary>
    /// The refresh token value
    /// </summary>
    public string Token { get; set; } = string.Empty;
    
    /// <summary>
    /// JWT ID (jti) that this refresh token can refresh
    /// </summary>
    public string JwtId { get; set; } = string.Empty;
    
    /// <summary>
    /// Token expiry date
    /// </summary>
    public DateTime ExpiresAt { get; set; }
    
    /// <summary>
    /// Indicates if the token has been used
    /// </summary>
    public bool IsUsed { get; set; } = false;
    
    /// <summary>
    /// Indicates if the token has been revoked
    /// </summary>
    public bool IsRevoked { get; set; } = false;
    
    /// <summary>
    /// Date when the token was used
    /// </summary>
    public DateTime? UsedAt { get; set; }
    
    /// <summary>
    /// Date when the token was revoked
    /// </summary>
    public DateTime? RevokedAt { get; set; }
    
    /// <summary>
    /// Reason for revocation
    /// </summary>
    public string? RevocationReason { get; set; }
    
    /// <summary>
    /// IP address when token was created
    /// </summary>
    public string? IpAddress { get; set; }
    
    /// <summary>
    /// User agent when token was created
    /// </summary>
    public string? UserAgent { get; set; }
    
    /// <summary>
    /// Navigation property to User
    /// </summary>
    public virtual User User { get; set; } = null!;
    
    /// <summary>
    /// Checks if the token is expired
    /// </summary>
    public bool IsExpired => DateTime.UtcNow > ExpiresAt;
    
    /// <summary>
    /// Checks if the token is valid (not used, not revoked, not expired)
    /// </summary>
    public bool IsValid => !IsUsed && !IsRevoked && !IsExpired;
}
