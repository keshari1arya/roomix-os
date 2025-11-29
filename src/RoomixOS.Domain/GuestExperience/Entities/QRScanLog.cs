using RoomixOS.Domain.Common;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Domain.GuestExperience.Entities;

/// <summary>
/// Audit log for QR code scan attempts
/// </summary>
public class QRScanLog : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public Guid QRAccessId { get; set; }
    public Guid? GuestSessionId { get; set; }
    
    /// <summary>
    /// Room number that was scanned
    /// </summary>
    public string RoomNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// QR code that was scanned
    /// </summary>
    public string QRCodeId { get; set; } = string.Empty;
    
    /// <summary>
    /// When the scan occurred
    /// </summary>
    public DateTime ScannedAt { get; set; }
    
    /// <summary>
    /// Result of the scan attempt
    /// </summary>
    public ScanResult Result { get; set; }
    
    /// <summary>
    /// IP address of the scanning device
    /// </summary>
    public string? IpAddress { get; set; }
    
    /// <summary>
    /// User agent of the scanning device
    /// </summary>
    public string? UserAgent { get; set; }
    
    /// <summary>
    /// Device type (mobile, tablet, desktop)
    /// </summary>
    public string? DeviceType { get; set; }
    
    /// <summary>
    /// Error message if scan failed
    /// </summary>
    public string? ErrorMessage { get; set; }
    
    /// <summary>
    /// Additional metadata about the scan
    /// </summary>
    public string? Metadata { get; set; }
    
    /// <summary>
    /// Whether this scan resulted in a session creation
    /// </summary>
    public bool CreatedSession { get; set; }
    
    /// <summary>
    /// Geolocation data if available (latitude, longitude)
    /// </summary>
    public string? Location { get; set; }
    
    /// <summary>
    /// Referrer URL if applicable
    /// </summary>
    public string? Referrer { get; set; }
    
    // Navigation properties
    public virtual QRAccess QRAccess { get; set; } = null!;
    public virtual GuestLoginSession? GuestSession { get; set; }
}
