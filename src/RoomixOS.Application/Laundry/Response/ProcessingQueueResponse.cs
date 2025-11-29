using RoomixOS.Domain.Laundry.Enums;

namespace RoomixOS.Application.Laundry.Response;

/// <summary>
/// Response DTO for staff processing queue
/// </summary>
public sealed class ProcessingQueueResponse
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public string? RoomNumber { get; set; }
    public LaundryServiceType ServiceType { get; set; }
    public LaundryExpressOption ExpressOption { get; set; }
    public LaundryRequestStatus Status { get; set; }
    public DateTime? PickupScheduledFor { get; set; }
    public DateTime? DeliveryScheduledFor { get; set; }
    public DateTime? PickupCompletedAt { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public string? AssignedToUserName { get; set; }
    public int TotalItems { get; set; }
    public int ItemsWithSpecialCare { get; set; }
    public bool IsExpress { get; set; }
    public bool IsOverdue { get; set; }
    public DateTime CreatedAt { get; set; }
}

