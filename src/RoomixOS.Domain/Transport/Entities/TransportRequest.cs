using RoomixOS.Domain.Common;
using RoomixOS.Domain.Transport.Enums;

namespace RoomixOS.Domain.Transport.Entities;

/// <summary>
/// Represents a guest transport request (airport transfer, local transport, car rental, tours)
/// </summary>
public class TransportRequest : BaseTenantEntity
{
    public Guid HotelId { get; set; }

    /// <summary>
    /// User ID who created the request (guest)
    /// </summary>
    public Guid RequestedBy { get; set; }

    public TransportType TransportType { get; set; }

    public string PickupLocation { get; set; } = string.Empty;

    public DateTime PickupDateTime { get; set; }

    /// <summary>
    /// Dropoff location (optional for some transport types)
    /// </summary>
    public string? DropoffLocation { get; set; }

    public int PassengerCount { get; set; }

    /// <summary>
    /// Special requests or notes from the guest
    /// </summary>
    public string? SpecialRequests { get; set; }

    /// <summary>
    /// Fixed price for this transport type
    /// </summary>
    public decimal EstimatedPrice { get; set; }

    /// <summary>
    /// Actual price charged (can be updated by manager)
    /// </summary>
    public decimal? ActualPrice { get; set; }

    public TransportStatus Status { get; set; } = TransportStatus.Pending;

    /// <summary>
    /// Driver assigned to this request
    /// </summary>
    public Guid? AssignedToDriverId { get; set; }

    /// <summary>
    /// Estimated duration in minutes
    /// </summary>
    public int EstimatedDurationMinutes { get; set; }

    /// <summary>
    /// Actual duration in minutes
    /// </summary>
    public int? ActualDurationMinutes { get; set; }

    /// <summary>
    /// Type of vehicle used (e.g., Sedan, SUV, Van)
    /// </summary>
    public string? VehicleType { get; set; }

    /// <summary>
    /// Vehicle number/license plate
    /// </summary>
    public string? VehicleNumber { get; set; }

    /// <summary>
    /// Internal notes for drivers/managers
    /// </summary>
    public string? DriverNotes { get; set; }

    /// <summary>
    /// When the request was created
    /// </summary>
    public DateTime RequestedUtc { get; set; }

    /// <summary>
    /// When the request was assigned to a driver
    /// </summary>
    public DateTime? AssignedAtUtc { get; set; }

    /// <summary>
    /// When the driver started the trip
    /// </summary>
    public DateTime? StartedAtUtc { get; set; }

    /// <summary>
    /// When the trip was completed
    /// </summary>
    public DateTime? CompletedAtUtc { get; set; }

    /// <summary>
    /// Additional notes (can be updated by staff) - Legacy field
    /// </summary>
    public string? Notes { get; set; }
}
