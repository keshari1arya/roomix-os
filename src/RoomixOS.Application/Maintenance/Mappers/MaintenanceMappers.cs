using System.Text.Json;
using RoomixOS.Application.Maintenance.Requests;
using RoomixOS.Application.Maintenance.Responses;
using RoomixOS.Domain.Maintenance.Entities;
using RoomixOS.Domain.Maintenance.Enums;

namespace RoomixOS.Application.Maintenance.Mappers;

/// <summary>
/// Extension methods for mapping Maintenance entities to DTOs
/// </summary>
public static class MaintenanceMappers
{
    /// <summary>
    /// Maps CreateMaintenanceRequestRequest to MaintenanceRequest entity
    /// </summary>
    public static MaintenanceRequest ToEntity(
        this CreateMaintenanceRequestRequest request,
        Guid hotelId,
        Guid tenantId,
        Guid? requestedBy)
    {
        var entity = new MaintenanceRequest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            RoomId = request.RoomId ?? null,
            LocationDescription = request.LocationDescription,
            RequestedBy = requestedBy,
            Title = request.Title,
            Description = request.Description,
            RequestType = request.RequestType,
            Priority = request.Priority,
            Urgency = request.Urgency,
            Status = MaintenanceStatus.Pending,
            Notes = request.Notes,
            RequestedAt = DateTime.UtcNow,
            ScheduledForUtc = request.ScheduledForUtc,
            EstimatedDurationMinutes = request.EstimatedDurationMinutes,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = requestedBy ?? Guid.Empty
        };

        // Serialize photo asset IDs to JSON
        if (request.PhotoAssetIds != null && request.PhotoAssetIds.Any())
        {
            entity.PhotoAssetIds = JsonSerializer.Serialize(request.PhotoAssetIds);
        }

        return entity;
    }

    /// <summary>
    /// Maps MaintenanceRequest to MaintenanceRequestResponse
    /// </summary>
    public static MaintenanceRequestResponse ToDto(this MaintenanceRequest request) => new()
    {
        Id = request.Id,
        HotelId = request.HotelId,
        RoomId = request.RoomId,
        RoomNumber = null,
        LocationDescription = request.LocationDescription,
        RequestedBy = request.RequestedBy,
        Title = request.Title,
        Description = request.Description,
        RequestType = request.RequestType,
        Priority = request.Priority,
        Urgency = request.Urgency,
        Status = request.Status,
        RequestedAt = request.RequestedAt,
        ScheduledForUtc = request.ScheduledForUtc,
        CompletedAt = request.CompletedAt,
        AssignedToUserId = request.AssignedToUserId,
        Notes = request.Notes,
        EstimatedDurationMinutes = request.EstimatedDurationMinutes,
        ActualDurationMinutes = request.ActualDurationMinutes,
        CreatedAt = request.CreatedAt,
        CreatedBy = request.CreatedBy
    };

    /// <summary>
    /// Maps MaintenanceRequest to MaintenanceRequestResponse with room number populated
    /// </summary>
    public static MaintenanceRequestResponse ToDto(this MaintenanceRequest request, string? roomNumber)
    {
        var dto = request.ToDto();
        dto.RoomNumber = roomNumber;
        return dto;
    }

    /// <summary>
    /// Maps MaintenanceRequest to MaintenanceRequestResponse with room number and assigned user name
    /// </summary>
    public static MaintenanceRequestResponse ToDto(
        this MaintenanceRequest request,
        string? roomNumber,
        string? assignedFirstName,
        string? assignedLastName)
    {
        var dto = request.ToDto(roomNumber);
        if (!string.IsNullOrWhiteSpace(assignedFirstName) || !string.IsNullOrWhiteSpace(assignedLastName))
        {
            dto.AssignedToUserName = string.Join(" ", new[] { assignedFirstName, assignedLastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
        }
        return dto;
    }

    /// <summary>
    /// Maps MaintenanceRequest to MaintenanceRequestDetailsResponse
    /// </summary>
    public static MaintenanceRequestDetailsResponse ToDetailsDto(
        this MaintenanceRequest request,
        string? roomNumber = null,
        string? assignedFirstName = null,
        string? assignedLastName = null)
    {
        var dto = new MaintenanceRequestDetailsResponse
        {
            Id = request.Id,
            HotelId = request.HotelId,
            RoomId = request.RoomId,
            RoomNumber = roomNumber,
            LocationDescription = request.LocationDescription,
            Title = request.Title,
            Description = request.Description,
            RequestType = request.RequestType,
            Priority = request.Priority,
            Urgency = request.Urgency,
            Status = request.Status,
            RequestedBy = request.RequestedBy,
            RequestedAt = request.RequestedAt,
            AssignedToUserId = request.AssignedToUserId,
            AssignedAt = request.AssignedAt,
            StartedAt = request.StartedAt,
            ScheduledForUtc = request.ScheduledForUtc,
            CompletedAt = request.CompletedAt,
            Notes = request.Notes,
            EstimatedDurationMinutes = request.EstimatedDurationMinutes,
            ActualDurationMinutes = request.ActualDurationMinutes,
            CompletionNotes = request.CompletionNotes,
            ResolutionDetails = request.ResolutionDetails,
            SatisfactionRating = request.SatisfactionRating,
            GuestFeedback = request.GuestFeedback,
            IsEscalated = request.IsEscalated,
            EscalatedAt = request.EscalatedAt,
            EscalationReason = request.EscalationReason,
            CancellationReason = request.CancellationReason,
            CancelledAt = request.CancelledAt,
            CreatedAt = request.CreatedAt,
            CreatedBy = request.CreatedBy
        };

        // Deserialize photo asset IDs from JSON
        if (!string.IsNullOrEmpty(request.PhotoAssetIds))
        {
            try
            {
                dto.PhotoAssetIds = JsonSerializer.Deserialize<List<Guid>>(request.PhotoAssetIds);
            }
            catch
            {
                dto.PhotoAssetIds = new List<Guid>();
            }
        }

        // Set assigned user name
        if (!string.IsNullOrWhiteSpace(assignedFirstName) || !string.IsNullOrWhiteSpace(assignedLastName))
        {
            dto.AssignedToUserName = string.Join(" ", new[] { assignedFirstName, assignedLastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
        }

        return dto;
    }

    /// <summary>
    /// Deserializes photo asset IDs from JSON string
    /// </summary>
    public static List<Guid>? DeserializePhotoAssetIds(string? photoAssetIdsJson)
    {
        if (string.IsNullOrEmpty(photoAssetIdsJson))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<List<Guid>>(photoAssetIdsJson);
        }
        catch
        {
            return null;
        }
    }
}

