using RoomixOS.Domain.Common;
using RoomixOS.Domain.Maintenance.Enums;

namespace RoomixOS.Domain.Maintenance.Entities;

/// <summary>
/// Represents a maintenance request for hotel facilities, rooms, or common areas
/// </summary>
public class MaintenanceRequest : BaseTenantEntity
{
    /// <summary>
    /// Hotel where the maintenance is needed
    /// </summary>
    public Guid HotelId { get; set; }

    /// <summary>
    /// Room ID if maintenance is for a specific room (nullable for non-room locations)
    /// Required for guest requests, optional for staff/manager inspection requests
    /// </summary>
    public Guid? RoomId { get; set; }

    /// <summary>
    /// Location description for non-room locations (e.g., "Lobby", "Elevator 2", "Pool Area")
    /// Required when RoomId is null
    /// </summary>
    public string? LocationDescription { get; set; }

    /// <summary>
    /// User ID who created the request (Guest, Maintenance Staff, or Manager)
    /// </summary>
    public Guid? RequestedBy { get; set; }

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
    /// Priority level of the request
    /// </summary>
    public MaintenancePriority Priority { get; set; }

    /// <summary>
    /// Urgency level indicating when maintenance should be completed
    /// </summary>
    public MaintenanceUrgency Urgency { get; set; }

    /// <summary>
    /// Current status of the request
    /// </summary>
    public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Pending;

    /// <summary>
    /// Staff member assigned to handle this request
    /// </summary>
    public Guid? AssignedToUserId { get; set; }

    /// <summary>
    /// Photo/video evidence Asset IDs (stored as JSON array of GUIDs)
    /// </summary>
    public string? PhotoAssetIds { get; set; }

    /// <summary>
    /// Additional notes from staff or manager
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// When the request was created
    /// </summary>
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Scheduled time for maintenance (for preventive or scheduled maintenance)
    /// </summary>
    public DateTime? ScheduledForUtc { get; set; }

    /// <summary>
    /// When the request was assigned to staff
    /// </summary>
    public DateTime? AssignedAt { get; set; }

    /// <summary>
    /// When the staff member started working on the request
    /// </summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>
    /// When the request was completed
    /// </summary>
    public DateTime? CompletedAt { get; set; }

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
    public bool IsEscalated { get; set; } = false;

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
}

