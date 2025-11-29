using RoomixOS.Domain.Common;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Domain.GuestExperience.Entities;

/// <summary>
/// Audit log for PIN reset operations
/// </summary>
public class PinResetLog : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public Guid GuestId { get; set; }
    
    /// <summary>
    /// Room number at time of reset
    /// </summary>
    public string RoomNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Type of reset operation
    /// </summary>
    public PinResetType ResetType { get; set; }
    
    /// <summary>
    /// Name of person who performed reset (staff name or "Guest")
    /// </summary>
    public string ResetBy { get; set; } = string.Empty;
    
    /// <summary>
    /// Staff user ID if reset was performed by staff
    /// </summary>
    public Guid? ResetByUserId { get; set; }
    
    /// <summary>
    /// Reason provided by staff for reset (optional)
    /// </summary>
    public string? Reason { get; set; }
    
    /// <summary>
    /// Whether the new PIN is temporary and must be reset by guest
    /// </summary>
    public bool IsTemporaryPin { get; set; }
    
    /// <summary>
    /// When the reset occurred
    /// </summary>
    public DateTime ResetAt { get; set; }
    
    /// <summary>
    /// IP address of the client making the request
    /// </summary>
    public string? IpAddress { get; set; }
    
    /// <summary>
    /// User agent of the client making the request
    /// </summary>
    public string? UserAgent { get; set; }
    
    /// <summary>
    /// Device type (mobile, tablet, desktop)
    /// </summary>
    public string? DeviceType { get; set; }
    
    /// <summary>
    /// Whether the reset operation was successful
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// Error message if reset failed
    /// </summary>
    public string? ErrorMessage { get; set; }
    
    /// <summary>
    /// Additional metadata as JSON string
    /// </summary>
    public string? Metadata { get; set; }
}

