using RoomixOS.Domain.Common;
using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Domain.Housekeeping.Entities;

/// <summary>
/// Base entity for all housekeeping requests
/// </summary>
public class HousekeepingRequest : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public Guid RoomId { get; set; }

    /// <summary>
    /// User ID who created the request (nullable for auto/system requests)
    /// </summary>
    public Guid? RequestedBy { get; set; }

    public RequestType RequestType { get; set; }
    public RequestPriority Priority { get; set; }
    public UrgencyLevel UrgencyLevel { get; set; }
    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public DateTime RequestedUtc { get; set; }
    public DateTime? ScheduledForUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }

    /// <summary>
    /// Staff member assigned to this request
    /// </summary>
    public Guid? AssignedToUserId { get; set; }

    public string? Notes { get; set; }

    public bool IsRecurring { get; set; }
    public string? RecurrencePattern { get; set; }

    public int EstimatedDurationMinutes { get; set; }
    public int? ActualDurationMinutes { get; set; }

    // ==================== Status Transition Timestamps ====================

    /// <summary>
    /// When the request was moved to Assigned status
    /// </summary>
    public DateTime? AssignedAtUtc { get; set; }

    /// <summary>
    /// When the request was moved to InProgress status
    /// </summary>
    public DateTime? InProgressAtUtc { get; set; }

    /// <summary>
    /// When the request was escalated
    /// </summary>
    public DateTime? EscalatedAtUtc { get; set; }

    /// <summary>
    /// User who assigned the request to staff
    /// </summary>
    public Guid? AssignedByUserId { get; set; }

    /// <summary>
    /// User who last changed the status
    /// </summary>
    public Guid? StatusChangedByUserId { get; set; }

    // ==================== Structured Rating & Feedback ====================

    /// <summary>
    /// Guest rating (1-5 stars)
    /// </summary>
    public int? Rating { get; set; }

    /// <summary>
    /// Guest feedback comments (separate from Notes)
    /// </summary>
    public string? FeedbackComments { get; set; }

    /// <summary>
    /// When the request was rated
    /// </summary>
    public DateTime? RatedAtUtc { get; set; }

    /// <summary>
    /// User who rated the request (typically the guest)
    /// </summary>
    public Guid? RatedByUserId { get; set; }

    // ==================== Performance Metrics (Calculated) ====================

    /// <summary>
    /// Time from Requested to Assigned (in minutes)
    /// </summary>
    public int? TimeToAssignMinutes { get; set; }

    /// <summary>
    /// Time from Assigned to InProgress (in minutes)
    /// </summary>
    public int? TimeToStartMinutes { get; set; }

    /// <summary>
    /// Time from InProgress to Completed (in minutes)
    /// </summary>
    public int? TimeToCompleteMinutes { get; set; }

    /// <summary>
    /// Total time from Requested to Completed (in minutes)
    /// </summary>
    public int? TotalCycleTimeMinutes { get; set; }

    // ==================== Bottleneck Detection Flags ====================

    /// <summary>
    /// Indicates if request is stuck in Pending status beyond threshold
    /// </summary>
    public bool IsStuckInPending { get; set; }

    /// <summary>
    /// Indicates if request is stuck in Assigned status beyond threshold
    /// </summary>
    public bool IsStuckInAssigned { get; set; }

    /// <summary>
    /// Indicates if request is stuck in InProgress status beyond threshold
    /// </summary>
    public bool IsStuckInProgress { get; set; }

    /// <summary>
    /// Timestamp of the last status change
    /// </summary>
    public DateTime? LastStatusChangeUtc { get; set; }
}

