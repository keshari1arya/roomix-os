using RoomixOS.Application.Housekeeping.Requests;
using RoomixOS.Application.Housekeeping.Responses;
using RoomixOS.Domain.Housekeeping.Entities;
using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Application.Housekeeping.Mappers;

/// <summary>
/// Extension methods for mapping Housekeeping entities to DTOs
/// </summary>
public static class HousekeepingMappers
{
    /// <summary>
    /// Maps HousekeepingRequest to HousekeepingRequestResponse
    /// </summary>
    public static HousekeepingRequestResponse ToDto(this HousekeepingRequest request) => new()
    {
        Id = request.Id,
        HotelId = request.HotelId,
        RoomId = request.RoomId,
        RoomNumber = null,
        RequestedBy = request.RequestedBy,
        RequestType = request.RequestType,
        Priority = request.Priority,
        UrgencyLevel = request.UrgencyLevel,
        Status = request.Status,
        RequestedUtc = request.RequestedUtc,
        ScheduledForUtc = request.ScheduledForUtc,
        CompletedAtUtc = request.CompletedAtUtc,
        AssignedToUserId = request.AssignedToUserId,
        Notes = request.Notes,
        IsRecurring = request.IsRecurring,
        RecurrencePattern = request.RecurrencePattern,
        EstimatedDurationMinutes = request.EstimatedDurationMinutes,
        ActualDurationMinutes = request.ActualDurationMinutes,
        TimeToAssignMinutes = request.TimeToAssignMinutes,
        TimeToStartMinutes = request.TimeToStartMinutes,
        TimeToCompleteMinutes = request.TimeToCompleteMinutes,
        TotalCycleTimeMinutes = request.TotalCycleTimeMinutes,
        IsStuckInPending = request.IsStuckInPending,
        IsStuckInAssigned = request.IsStuckInAssigned,
        IsStuckInProgress = request.IsStuckInProgress,
        Rating = request.Rating,
        FeedbackComments = request.FeedbackComments,
        CreatedAt = request.CreatedAt,
        CreatedBy = request.CreatedBy
    };

    /// <summary>
    /// Maps HousekeepingRequest to HousekeepingRequestResponse with room number populated
    /// </summary>
    public static HousekeepingRequestResponse ToDto(this HousekeepingRequest request, string? roomNumber)
    {
        var dto = request.ToDto();
        dto.RoomNumber = roomNumber;
        return dto;
    }

    /// <summary>
    /// Maps HousekeepingRequest to HousekeepingRequestResponse with room number and assigned user name
    /// </summary>
    public static HousekeepingRequestResponse ToDto(
        this HousekeepingRequest request,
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
    /// Maps HousekeepingRequest with CleaningTask to CleaningRequestResponse
    /// </summary>
    public static CleaningRequestResponse ToCleaningDto(
        this HousekeepingRequest request,
        CleaningTask? cleaningTask)
    {
        var response = new CleaningRequestResponse
        {
            Id = request.Id,
            HotelId = request.HotelId,
            RoomId = request.RoomId,
            RequestedBy = request.RequestedBy,
            RequestType = request.RequestType,
            Priority = request.Priority,
            UrgencyLevel = request.UrgencyLevel,
            Status = request.Status,
            RequestedUtc = request.RequestedUtc,
            ScheduledForUtc = request.ScheduledForUtc,
            CompletedAtUtc = request.CompletedAtUtc,
            AssignedToUserId = request.AssignedToUserId,
            Notes = request.Notes,
            IsRecurring = request.IsRecurring,
            RecurrencePattern = request.RecurrencePattern,
            EstimatedDurationMinutes = request.EstimatedDurationMinutes,
            ActualDurationMinutes = request.ActualDurationMinutes,
            CreatedAt = request.CreatedAt,
            CreatedBy = request.CreatedBy
        };

        if (cleaningTask != null)
        {
            response.CleaningTaskId = cleaningTask.Id;
            response.CleaningType = cleaningTask.CleaningType;
            response.SpecialRequests = cleaningTask.SpecialRequests;
            response.QualityCheck = cleaningTask.QualityCheck;
            response.QualityCheckedBy = cleaningTask.QualityCheckedBy;
            response.QualityCheckedAt = cleaningTask.QualityCheckedAt;
            response.IssuesFound = cleaningTask.IssuesFound;
        }

        return response;
    }

    /// <summary>
    /// Maps HousekeepingRequest with AmenityRequest to AmenityRequestResponse
    /// </summary>
    public static AmenityRequestResponse ToAmenityDto(
        this HousekeepingRequest request,
        AmenityRequest? amenityRequest)
    {
        var response = new AmenityRequestResponse
        {
            Id = request.Id,
            HotelId = request.HotelId,
            RoomId = request.RoomId,
            RequestedBy = request.RequestedBy,
            RequestType = request.RequestType,
            Priority = request.Priority,
            UrgencyLevel = request.UrgencyLevel,
            Status = request.Status,
            RequestedUtc = request.RequestedUtc,
            ScheduledForUtc = request.ScheduledForUtc,
            CompletedAtUtc = request.CompletedAtUtc,
            AssignedToUserId = request.AssignedToUserId,
            Notes = request.Notes,
            IsRecurring = request.IsRecurring,
            RecurrencePattern = request.RecurrencePattern,
            EstimatedDurationMinutes = request.EstimatedDurationMinutes,
            ActualDurationMinutes = request.ActualDurationMinutes,
            CreatedAt = request.CreatedAt,
            CreatedBy = request.CreatedBy
        };

        if (amenityRequest != null)
        {
            response.AmenityRequestId = amenityRequest.Id;
            response.RequestedItems = amenityRequest.RequestedItems;
            response.DeliveredItems = amenityRequest.DeliveredItems;
        }

        return response;
    }

    /// <summary>
    /// Maps HousekeepingRequest to HousekeepingRequestDetailsResponse with full details
    /// Note: This method requires the related CleaningTask and AmenityRequest entities to be loaded
    /// </summary>
    public static HousekeepingRequestDetailsResponse ToDetailsDto(
        this HousekeepingRequest request,
        CleaningTask? cleaningTask = null,
        AmenityRequest? amenityRequest = null) => new()
        {
            Id = request.Id,
            HotelId = request.HotelId,
            RoomId = request.RoomId,
            RoomNumber = null,
            RequestType = request.RequestType,
            Priority = request.Priority,
            Status = request.Status,
            Notes = request.Notes,
            RequestedByUserId = request.RequestedBy ?? Guid.Empty,
            RequestedUtc = request.RequestedUtc,
            AssignedToUserId = request.AssignedToUserId,
            AssignedAtUtc = request.AssignedAtUtc,
            ScheduledForUtc = request.ScheduledForUtc,
            CompletedAtUtc = request.CompletedAtUtc,
            CompletionNotes = null, // Not available in base entity
            GuestRating = request.Rating,
            GuestComments = request.FeedbackComments,
            TimeToAssignMinutes = request.TimeToAssignMinutes,
            TimeToStartMinutes = request.TimeToStartMinutes,
            TimeToCompleteMinutes = request.TimeToCompleteMinutes,
            TotalCycleTimeMinutes = request.TotalCycleTimeMinutes,
            IsStuckInPending = request.IsStuckInPending,
            IsStuckInAssigned = request.IsStuckInAssigned,
            IsStuckInProgress = request.IsStuckInProgress,
            Cleaning = request.RequestType == Domain.Housekeeping.Enums.RequestType.Cleaning && cleaningTask != null ? new CleaningDetails
            {
                CleaningType = cleaningTask.CleaningType,
                SpecialRequests = cleaningTask.SpecialRequests
            } : null,
            Amenity = request.RequestType == Domain.Housekeeping.Enums.RequestType.Amenity && amenityRequest != null ? new AmenityDetails
            {
                RequestedItems = !string.IsNullOrEmpty(amenityRequest.RequestedItems)
                ? amenityRequest.RequestedItems.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                : new List<string>(),
                DeliveredItems = !string.IsNullOrEmpty(amenityRequest.DeliveredItems)
                ? amenityRequest.DeliveredItems.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                : new List<string>(),
                Notes = amenityRequest.Notes
            } : null
        };

    /// <summary>
    /// Maps HousekeepingRequest to details response with room number populated
    /// </summary>
    public static HousekeepingRequestDetailsResponse ToDetailsDto(
        this HousekeepingRequest request,
        string? roomNumber,
        CleaningTask? cleaningTask = null,
        AmenityRequest? amenityRequest = null)
    {
        var dto = request.ToDetailsDto(cleaningTask, amenityRequest);
        dto.RoomNumber = roomNumber;
        return dto;
    }

    /// <summary>
    /// Maps to details response including room number and assigned user name
    /// </summary>
    public static HousekeepingRequestDetailsResponse ToDetailsDto(
        this HousekeepingRequest request,
        string? roomNumber,
        string? assignedFirstName,
        string? assignedLastName,
        CleaningTask? cleaningTask = null,
        AmenityRequest? amenityRequest = null)
    {
        var dto = request.ToDetailsDto(roomNumber, cleaningTask, amenityRequest);
        if (!string.IsNullOrWhiteSpace(assignedFirstName) || !string.IsNullOrWhiteSpace(assignedLastName))
        {
            dto.AssignedToUserName = string.Join(" ", new[] { assignedFirstName, assignedLastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
        }
        return dto;
    }

    // ==================== Request to Entity Mappers ====================

    /// <summary>
    /// Maps CreateHousekeepingRequestRequest to HousekeepingRequest entity
    /// </summary>
    public static HousekeepingRequest ToEntity(
        this CreateHousekeepingRequestRequest request,
        Guid hotelId,
        Guid tenantId,
        Guid userId)
    {
        return new HousekeepingRequest
        {
            Id = Guid.NewGuid(),
            HotelId = hotelId,
            RoomId = request.RoomId,
            RequestType = request.RequestType,
            Priority = request.Priority,
            Status = RequestStatus.Pending,
            Notes = request.Notes,
            RequestedBy = userId,
            RequestedUtc = DateTime.UtcNow,
            ScheduledForUtc = request.Cleaning?.ScheduledForUtc,
            TenantId = tenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = userId
        };
    }

    /// <summary>
    /// Maps CleaningRequestDetails to CleaningTask entity
    /// </summary>
    public static CleaningTask ToEntity(
        this CleaningRequestDetails cleaningDetails,
        Guid housekeepingRequestId,
        Guid roomId,
        Guid tenantId,
        Guid userId)
    {
        return new CleaningTask
        {
            Id = Guid.NewGuid(),
            HousekeepingRequestId = housekeepingRequestId,
            RoomId = roomId,
            CleaningType = cleaningDetails.CleaningType,
            SpecialRequests = cleaningDetails.SpecialRequests,
            TenantId = tenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = userId
        };
    }

    /// <summary>
    /// Maps AmenityRequestDetails to AmenityRequest entity
    /// </summary>
    public static AmenityRequest ToEntity(
        this AmenityRequestDetails amenityDetails,
        Guid housekeepingRequestId,
        Guid roomId,
        Guid tenantId,
        Guid userId)
    {
        return new AmenityRequest
        {
            Id = Guid.NewGuid(),
            HousekeepingRequestId = housekeepingRequestId,
            RoomId = roomId,
            RequestedItems = string.Join(",", amenityDetails.RequestedItems),
            Notes = amenityDetails.Notes,
            TenantId = tenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = userId
        };
    }
}
