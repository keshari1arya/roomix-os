using RoomixOS.Domain.Maintenance.Enums;

namespace RoomixOS.Application.Maintenance.Responses;

/// <summary>
/// Base response for maintenance requests (summary view)
/// </summary>
public class MaintenanceRequestResponse
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public Guid? RoomId { get; set; }
    public string? RoomNumber { get; set; }
    public string? LocationDescription { get; set; }
    public Guid? RequestedBy { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public MaintenanceRequestType RequestType { get; set; }
    public MaintenancePriority Priority { get; set; }
    public MaintenanceUrgency Urgency { get; set; }
    public MaintenanceStatus Status { get; set; }

    public DateTime RequestedAt { get; set; }
    public DateTime? ScheduledForUtc { get; set; }
    public DateTime? CompletedAt { get; set; }

    public Guid? AssignedToUserId { get; set; }
    public string? AssignedToUserName { get; set; }
    public string? Notes { get; set; }

    public List<Guid>? PhotoAssetIds { get; set; }

    public int? EstimatedDurationMinutes { get; set; }
    public int? ActualDurationMinutes { get; set; }

    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
}

