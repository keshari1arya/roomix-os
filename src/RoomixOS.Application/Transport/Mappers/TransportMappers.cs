using RoomixOS.Application.Transport.Requests;
using RoomixOS.Application.Transport.Responses;
using RoomixOS.Domain.Transport.Entities;
using RoomixOS.Domain.Transport.Enums;

namespace RoomixOS.Application.Transport.Mappers;

/// <summary>
/// Extension methods for mapping between Transport entities and DTOs
/// </summary>
public static class TransportMappers
{
    /// <summary>
    /// Maps CreateTransportRequestRequest to TransportRequest entity
    /// </summary>
    public static TransportRequest ToEntity(
        this CreateTransportRequestRequest request,
        Guid hotelId,
        Guid tenantId,
        Guid requestedBy,
        decimal estimatedPrice)
    {
        return new TransportRequest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RequestedBy = requestedBy,
            TransportType = request.TransportType,
            PickupLocation = request.PickupLocation,
            PickupDateTime = request.PickupDateTime,
            DropoffLocation = request.DropoffLocation,
            PassengerCount = request.PassengerCount,
            SpecialRequests = request.SpecialRequests,
            EstimatedPrice = estimatedPrice,
            Status = TransportStatus.Pending,
            RequestedUtc = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = requestedBy
        };
    }

    /// <summary>
    /// Maps TransportRequest entity to TransportRequestResponse (list view)
    /// </summary>
    public static TransportRequestResponse ToDto(
        this TransportRequest entity,
        string? assignedToDriverName = null)
    {
        return new TransportRequestResponse
        {
            Id = entity.Id,
            HotelId = entity.HotelId,
            RequestedBy = entity.RequestedBy,
            TransportType = entity.TransportType,
            PickupLocation = entity.PickupLocation,
            PickupDateTime = entity.PickupDateTime,
            DropoffLocation = entity.DropoffLocation,
            PassengerCount = entity.PassengerCount,
            EstimatedPrice = entity.EstimatedPrice,
            Status = entity.Status,
            AssignedToDriverId = entity.AssignedToDriverId,
            AssignedToDriverName = assignedToDriverName,
            RequestedUtc = entity.RequestedUtc,
            AssignedAtUtc = entity.AssignedAtUtc,
            CompletedAtUtc = entity.CompletedAtUtc
        };
    }

    /// <summary>
    /// Maps TransportRequest entity to TransportRequestDetailsResponse (detail view)
    /// </summary>
    public static TransportRequestDetailsResponse ToDetailsDto(
        this TransportRequest entity,
        string? assignedToDriverFirstName = null,
        string? assignedToDriverLastName = null)
    {
        string? assignedToDriverName = null;
        if (!string.IsNullOrWhiteSpace(assignedToDriverFirstName) && !string.IsNullOrWhiteSpace(assignedToDriverLastName))
        {
            assignedToDriverName = $"{assignedToDriverFirstName} {assignedToDriverLastName}";
        }

        return new TransportRequestDetailsResponse
        {
            Id = entity.Id,
            HotelId = entity.HotelId,
            RequestedBy = entity.RequestedBy,
            TransportType = entity.TransportType,
            PickupLocation = entity.PickupLocation,
            PickupDateTime = entity.PickupDateTime,
            DropoffLocation = entity.DropoffLocation,
            PassengerCount = entity.PassengerCount,
            SpecialRequests = entity.SpecialRequests,
            EstimatedPrice = entity.EstimatedPrice,
            ActualPrice = entity.ActualPrice,
            Status = entity.Status,
            AssignedToDriverId = entity.AssignedToDriverId,
            AssignedToDriverFirstName = assignedToDriverFirstName,
            AssignedToDriverLastName = assignedToDriverLastName,
            AssignedToDriverName = assignedToDriverName,
            EstimatedDurationMinutes = entity.EstimatedDurationMinutes,
            ActualDurationMinutes = entity.ActualDurationMinutes,
            VehicleType = entity.VehicleType,
            VehicleNumber = entity.VehicleNumber,
            DriverNotes = entity.DriverNotes,
            RequestedUtc = entity.RequestedUtc,
            AssignedAtUtc = entity.AssignedAtUtc,
            StartedAtUtc = entity.StartedAtUtc,
            CompletedAtUtc = entity.CompletedAtUtc,
            Notes = entity.Notes,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }
}
