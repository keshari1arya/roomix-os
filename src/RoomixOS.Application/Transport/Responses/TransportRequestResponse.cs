using RoomixOS.Domain.Transport.Enums;

namespace RoomixOS.Application.Transport.Responses;

/// <summary>
/// Response DTO for transport request list view
/// </summary>
public sealed class TransportRequestResponse
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public Guid RequestedBy { get; set; }
    public TransportType TransportType { get; set; }
    public string PickupLocation { get; set; } = string.Empty;
    public DateTime PickupDateTime { get; set; }
    public string? DropoffLocation { get; set; }
    public int PassengerCount { get; set; }
    public decimal EstimatedPrice { get; set; }
    public TransportStatus Status { get; set; }
    public Guid? AssignedToDriverId { get; set; }
    public string? AssignedToDriverName { get; set; }
    public DateTime RequestedUtc { get; set; }
    public DateTime? AssignedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
}
