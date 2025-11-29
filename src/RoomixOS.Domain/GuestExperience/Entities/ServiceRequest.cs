using RoomixOS.Domain.Common;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Domain.GuestExperience.Entities;

/// <summary>
/// Represents a service request made by a guest
/// </summary>
public class ServiceRequest : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public Guid? GuestId { get; set; }
    public Guid? GuestSessionId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Type of service requested
    /// </summary>
    public ServiceRequestType Type { get; set; }
    
    /// <summary>
    /// Title/subject of the service request
    /// </summary>
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Detailed description of the request
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Current status of the request
    /// </summary>
    public ServiceRequestStatus Status { get; set; }
    
    /// <summary>
    /// Priority level of the request
    /// </summary>
    public ServiceRequestPriority Priority { get; set; }
    
    /// <summary>
    /// Staff member assigned to handle this request
    /// </summary>
    public Guid? AssignedToStaffId { get; set; }
    
    /// <summary>
    /// When the request was assigned to staff
    /// </summary>
    public DateTime? AssignedAt { get; set; }
    
    /// <summary>
    /// When the request was started (status changed to InProgress)
    /// </summary>
    public DateTime? StartedAt { get; set; }
    
    /// <summary>
    /// When the request was completed
    /// </summary>
    public DateTime? CompletedAt { get; set; }
    
    /// <summary>
    /// Expected completion time
    /// </summary>
    public DateTime? ExpectedCompletionAt { get; set; }
    
    /// <summary>
    /// Estimated duration in minutes
    /// </summary>
    public int? EstimatedDurationMinutes { get; set; }
    
    /// <summary>
    /// Actual duration in minutes
    /// </summary>
    public int? ActualDurationMinutes { get; set; }
    
    /// <summary>
    /// Guest's satisfaction rating (1-5)
    /// </summary>
    public int? SatisfactionRating { get; set; }
    
    /// <summary>
    /// Guest's feedback or comments
    /// </summary>
    public string? GuestFeedback { get; set; }
    
    /// <summary>
    /// Internal notes from staff
    /// </summary>
    public string? StaffNotes { get; set; }
    
    /// <summary>
    /// Whether the request requires follow-up
    /// </summary>
    public bool RequiresFollowUp { get; set; }
    
    /// <summary>
    /// Follow-up date if required
    /// </summary>
    public DateTime? FollowUpDate { get; set; }
    
    /// <summary>
    /// Reason for cancellation (if applicable)
    /// </summary>
    public string? CancellationReason { get; set; }
    
    /// <summary>
    /// Whether the request is urgent
    /// </summary>
    public bool IsUrgent { get; set; }
    
    /// <summary>
    /// Whether the request is confidential
    /// </summary>
    public bool IsConfidential { get; set; }
    
    // Navigation properties
    public virtual Guest? Guest { get; set; }
    public virtual GuestLoginSession? GuestSession { get; set; }
    public virtual ICollection<ServiceRequestUpdate> Updates { get; set; } = new List<ServiceRequestUpdate>();
    
}
