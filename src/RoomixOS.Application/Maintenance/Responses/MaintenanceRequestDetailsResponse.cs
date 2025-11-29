using RoomixOS.Domain.Maintenance.Enums;

namespace RoomixOS.Application.Maintenance.Responses;

/// <summary>
/// Detailed response for a maintenance request
/// </summary>
public sealed class MaintenanceRequestDetailsResponse
{
    /// <summary>
    /// Unique identifier of the request
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Hotel ID where the request was made
    /// </summary>
    public Guid HotelId { get; set; }

    /// <summary>
    /// Room ID if maintenance is for a specific room (nullable for non-room locations)
    /// </summary>
    public Guid? RoomId { get; set; }

    /// <summary>
    /// Human-friendly room number (e.g., "101")
    /// </summary>
    public string? RoomNumber { get; set; }

    /// <summary>
    /// Location description for non-room locations
    /// </summary>
    public string? LocationDescription { get; set; }

    /// <summary>
    /// Title/subject of the maintenance request
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the maintenance issue
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Type of maintenance request
    /// </summary>
    public MaintenanceRequestType RequestType { get; set; }

    /// <summary>
    /// Priority of the request
    /// </summary>
    public MaintenancePriority Priority { get; set; }

    /// <summary>
    /// Urgency level
    /// </summary>
    public MaintenanceUrgency Urgency { get; set; }

    /// <summary>
    /// Current status of the request
    /// </summary>
    public MaintenanceStatus Status { get; set; }

    /// <summary>
    /// User ID who made the request
    /// </summary>
    public Guid? RequestedBy { get; set; }

    /// <summary>
    /// When the request was made
    /// </summary>
    public DateTime RequestedAt { get; set; }

    /// <summary>
    /// User ID assigned to handle the request
    /// </summary>
    public Guid? AssignedToUserId { get; set; }

    /// <summary>
    /// User name assigned to handle the request
    /// </summary>
    public string? AssignedToUserName { get; set; }

    /// <summary>
    /// When the request was assigned
    /// </summary>
    public DateTime? AssignedAt { get; set; }

    /// <summary>
    /// When the staff member started working on the request
    /// </summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>
    /// Scheduled time for maintenance
    /// </summary>
    public DateTime? ScheduledForUtc { get; set; }

    /// <summary>
    /// When the request was completed
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Photo/video evidence Asset IDs
    /// </summary>
    public List<Guid>? PhotoAssetIds { get; set; }

    /// <summary>
    /// Additional notes
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Estimated duration in minutes
    /// </summary>
    public int? EstimatedDurationMinutes { get; set; }

    /// <summary>
    /// Actual duration in minutes
    /// </summary>
    public int? ActualDurationMinutes { get; set; }

    /// <summary>
    /// Completion notes from staff
    /// </summary>
    public string? CompletionNotes { get; set; }

    /// <summary>
    /// Resolution details (what was done to fix the issue)
    /// </summary>
    public string? ResolutionDetails { get; set; }

    /// <summary>
    /// Guest satisfaction rating (1-5) if request was from guest
    /// </summary>
    public int? SatisfactionRating { get; set; }

    /// <summary>
    /// Guest feedback comments
    /// </summary>
    public string? GuestFeedback { get; set; }

    /// <summary>
    /// Whether the request has been escalated
    /// </summary>
    public bool IsEscalated { get; set; }

    /// <summary>
    /// When the request was escalated
    /// </summary>
    public DateTime? EscalatedAt { get; set; }

    /// <summary>
    /// Reason for escalation
    /// </summary>
    public string? EscalationReason { get; set; }

    /// <summary>
    /// Reason for cancellation (if applicable)
    /// </summary>
    public string? CancellationReason { get; set; }

    /// <summary>
    /// When the request was cancelled
    /// </summary>
    public DateTime? CancelledAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
}

