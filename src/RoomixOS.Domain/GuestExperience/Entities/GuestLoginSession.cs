using RoomixOS.Domain.Common;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Domain.GuestExperience.Entities;

/// <summary>
/// Represents an active guest login session created via QR code scan
/// </summary>
public class GuestLoginSession : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public Guid GuestId { get; set; }
    public Guid RoomId { get; set; }
    
    /// <summary>
    /// QR code ID that was used to create this session
    /// </summary>
    public string QRCodeId { get; set; } = string.Empty;
    
    /// <summary>
    /// PIN code used for session authentication
    /// </summary>
    public string PinCode { get; set; } = string.Empty;
    
    /// <summary>
    /// When the PIN was generated
    /// </summary>
    public DateTime PinGeneratedAt { get; set; }
    
    /// <summary>
    /// When the PIN expires (null means no expiration)
    /// </summary>
    public DateTime? PinExpiresAt { get; set; }
    
    /// <summary>
    /// Whether the PIN is currently active
    /// </summary>
    public bool IsPinActive { get; set; } = true;
    
    /// <summary>
    /// Staff member who generated this PIN
    /// </summary>
    public string PinGeneratedBy { get; set; } = string.Empty;
    
    /// <summary>
    /// Number of times this PIN has been used
    /// </summary>
    public int PinUsageCount { get; set; }
    
    /// <summary>
    /// Last time this PIN was used
    /// </summary>
    public DateTime? PinLastUsedAt { get; set; }
    
    /// <summary>
    /// IP address from which PIN was last used
    /// </summary>
    public string? PinLastUsedIpAddress { get; set; }
    
    /// <summary>
    /// When the session was created (using base CreatedAt)
    /// </summary>
    
    /// <summary>
    /// When the session expires (default 2 hours)
    /// </summary>
    public DateTime ExpiresAt { get; set; }
    
    /// <summary>
    /// Last time the session was accessed/used
    /// </summary>
    public DateTime LastAccessedAt { get; set; }
    
    /// <summary>
    /// Current status of the session
    /// </summary>
    public SessionStatus Status { get; set; }
    
    /// <summary>
    /// IP address from which the session was created
    /// </summary>
    public string? IpAddress { get; set; }
    
    /// <summary>
    /// User agent of the device used to access the session
    /// </summary>
    public string? UserAgent { get; set; }
    
    /// <summary>
    /// Device type (mobile, tablet, desktop)
    /// </summary>
    public string? DeviceType { get; set; }
    
    /// <summary>
    /// Room number at the time of session creation
    /// </summary>
    public string RoomNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Number of service requests made in this session
    /// </summary>
    public int ServiceRequestCount { get; set; }
    
    /// <summary>
    /// Whether the session has been terminated by admin
    /// </summary>
    public bool IsTerminated { get; set; }
    
    /// <summary>
    /// Reason for session termination (if applicable)
    /// </summary>
    public string? TerminationReason { get; set; }
    
    // Navigation properties
    public virtual Guest Guest { get; set; } = null!;
    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    
    // Business methods
    /// <summary>
    /// Checks if the session is currently active and not expired
    /// </summary>
    public bool IsActive => Status == SessionStatus.Active && 
                           !IsTerminated && 
                           DateTime.UtcNow < ExpiresAt;
    
    /// <summary>
    /// Extends the session expiration by the specified minutes
    /// </summary>
    public void ExtendSession(int additionalMinutes = 120)
    {
        if (IsActive)
        {
            ExpiresAt = DateTime.UtcNow.AddMinutes(additionalMinutes);
            LastAccessedAt = DateTime.UtcNow;
        }
    }
    
    /// <summary>
    /// Terminates the session with a reason
    /// </summary>
    public void TerminateSession(string reason)
    {
        Status = SessionStatus.Terminated;
        IsTerminated = true;
        TerminationReason = reason;
    }
    
    // PIN Management methods
    /// <summary>
    /// Checks if the PIN is currently valid and active
    /// </summary>
    public bool IsPinValid => IsPinActive && 
                             (PinExpiresAt == null || DateTime.UtcNow < PinExpiresAt);
    
    /// <summary>
    /// Records PIN usage
    /// </summary>
    public void RecordPinUsage(string? ipAddress = null)
    {
        PinUsageCount++;
        PinLastUsedAt = DateTime.UtcNow;
        PinLastUsedIpAddress = ipAddress;
    }
    
    /// <summary>
    /// Deactivates the PIN
    /// </summary>
    public void DeactivatePin()
    {
        IsPinActive = false;
    }
    
    /// <summary>
    /// Changes the PIN code
    /// </summary>
    public void ChangePin(string newPinCode, string changedBy)
    {
        PinCode = newPinCode;
        PinGeneratedAt = DateTime.UtcNow;
        PinGeneratedBy = changedBy;
        PinUsageCount = 0;
        PinLastUsedAt = null;
        PinLastUsedIpAddress = null;
        IsPinActive = true;
    }
    
    /// <summary>
    /// Extends the PIN expiration
    /// </summary>
    public void ExtendPinExpiration(DateTime newExpirationDate)
    {
        if (IsPinActive)
        {
            PinExpiresAt = newExpirationDate;
        }
    }
}
