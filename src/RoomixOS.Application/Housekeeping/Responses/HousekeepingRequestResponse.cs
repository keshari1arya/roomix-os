using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Base response for all housekeeping requests
/// </summary>
public class HousekeepingRequestResponse
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public Guid RoomId { get; set; }
    public string? RoomNumber { get; set; }
    public Guid? RequestedBy { get; set; }

    public RequestType RequestType { get; set; }
    public RequestPriority Priority { get; set; }
    public UrgencyLevel UrgencyLevel { get; set; }
    public RequestStatus Status { get; set; }

    public DateTime RequestedUtc { get; set; }
    public DateTime? ScheduledForUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }

    public Guid? AssignedToUserId { get; set; }
    public string? AssignedToUserName { get; set; }
    public string? Notes { get; set; }

    public bool IsRecurring { get; set; }
    public string? RecurrencePattern { get; set; }

    public int EstimatedDurationMinutes { get; set; }
    public int? ActualDurationMinutes { get; set; }

    // Performance metrics
    public int? TimeToAssignMinutes { get; set; }
    public int? TimeToStartMinutes { get; set; }
    public int? TimeToCompleteMinutes { get; set; }
    public int? TotalCycleTimeMinutes { get; set; }

    // Bottleneck flags
    public bool IsStuckInPending { get; set; }
    public bool IsStuckInAssigned { get; set; }
    public bool IsStuckInProgress { get; set; }

    // Structured rating
    public int? Rating { get; set; }
    public string? FeedbackComments { get; set; }

    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
}

