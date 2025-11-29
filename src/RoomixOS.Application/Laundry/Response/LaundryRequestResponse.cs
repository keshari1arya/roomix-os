using RoomixOS.Domain.Laundry.Enums;

namespace RoomixOS.Application.Laundry.Response;

/// <summary>
/// Basic response DTO for a laundry request
/// </summary>
public sealed class LaundryRequestResponse
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public Guid RoomId { get; set; }
    public string? RoomNumber { get; set; }
    public Guid? RequestedBy { get; set; }
    public LaundryServiceType ServiceType { get; set; }
    public LaundryExpressOption ExpressOption { get; set; }
    public LaundryRequestStatus Status { get; set; }
    public DateTime? PickupScheduledFor { get; set; }
    public DateTime? DeliveryScheduledFor { get; set; }
    public DateTime? PickupCompletedAt { get; set; }
    public DateTime? DeliveryCompletedAt { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public string? AssignedToUserName { get; set; }
    public int TotalItems { get; set; }
    public decimal DeclaredValue { get; set; }
    public DateTime CreatedAt { get; set; }
}

