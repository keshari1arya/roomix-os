using RoomixOS.Domain.Transport.Enums;

namespace RoomixOS.Application.Transport.Responses;

/// <summary>
/// Response DTO for transport request detail view
/// </summary>
public sealed class TransportRequestDetailsResponse
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public Guid RequestedBy { get; set; }
    public TransportType TransportType { get; set; }
    public string PickupLocation { get; set; } = string.Empty;
    public DateTime PickupDateTime { get; set; }
    public string? DropoffLocation { get; set; }
    public int PassengerCount { get; set; }
    public string? SpecialRequests { get; set; }
    public decimal EstimatedPrice { get; set; }
    public decimal? ActualPrice { get; set; }
    public TransportStatus Status { get; set; }
    public Guid? AssignedToDriverId { get; set; }
    public string? AssignedToDriverFirstName { get; set; }
    public string? AssignedToDriverLastName { get; set; }
    public string? AssignedToDriverName { get; set; }
    public int EstimatedDurationMinutes { get; set; }
    public int? ActualDurationMinutes { get; set; }
    public string? VehicleType { get; set; }
    public string? VehicleNumber { get; set; }
    public string? DriverNotes { get; set; }
    public DateTime RequestedUtc { get; set; }
    public DateTime? AssignedAtUtc { get; set; }
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
