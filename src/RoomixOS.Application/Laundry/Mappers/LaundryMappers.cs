using RoomixOS.Application.Laundry.Request;
using RoomixOS.Application.Laundry.Response;
using RoomixOS.Domain.Laundry.Entities;
using RoomixOS.Domain.Laundry.Enums;

namespace RoomixOS.Application.Laundry.Mappers;

/// <summary>
/// Extension methods for mapping Laundry entities to DTOs
/// </summary>
public static class LaundryMappers
{
    /// <summary>
    /// Maps LaundryRequest to LaundryRequestResponse
    /// </summary>
    public static LaundryRequestResponse ToDto(this LaundryRequest request) => new()
    {
        Id = request.Id,
        HotelId = request.HotelId,
        RoomId = request.RoomId,
        RoomNumber = null,
        RequestedBy = request.RequestedBy,
        ServiceType = request.ServiceType,
        ExpressOption = request.ExpressOption,
        Status = request.Status,
        PickupScheduledFor = request.PickupScheduledFor,
        DeliveryScheduledFor = request.DeliveryScheduledFor,
        PickupCompletedAt = request.PickupCompletedAt,
        DeliveryCompletedAt = request.DeliveryCompletedAt,
        AssignedToUserId = request.AssignedToUserId,
        AssignedToUserName = null,
        TotalItems = request.TotalItems,
        DeclaredValue = request.DeclaredValue,
        CreatedAt = request.CreatedAt
    };

    /// <summary>
    /// Maps LaundryRequest to LaundryRequestResponse with room number populated
    /// </summary>
    public static LaundryRequestResponse ToDto(this LaundryRequest request, string? roomNumber)
    {
        var dto = request.ToDto();
        dto.RoomNumber = roomNumber;
        return dto;
    }

    /// <summary>
    /// Maps LaundryRequest to LaundryRequestResponse with room number and assigned user name
    /// </summary>
    public static LaundryRequestResponse ToDto(
        this LaundryRequest request,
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
    /// Maps LaundryItem to LaundryItemResponse
    /// </summary>
    public static LaundryItemResponse ToDto(this LaundryItem item) => new()
    {
        Id = item.Id,
        LaundryRequestId = item.LaundryRequestId,
        ItemName = item.ItemName,
        ItemType = item.ItemType,
        Quantity = item.Quantity,
        RequiresSpecialCare = item.RequiresSpecialCare,
        DeclaredValue = item.DeclaredValue,
        PhotoUrl = item.PhotoUrl,
        Status = item.Status,
        Notes = item.Notes,
        CreatedAt = item.CreatedAt
    };

    /// <summary>
    /// Maps LaundryProcessingLog to ProcessingLogResponse
    /// </summary>
    public static ProcessingLogResponse ToDto(this LaundryProcessingLog log) => new()
    {
        Id = log.Id,
        LaundryRequestId = log.LaundryRequestId,
        Stage = log.Stage,
        ProcessedBy = log.ProcessedBy,
        ProcessedByName = null,
        ProcessedAt = log.ProcessedAt,
        Notes = log.Notes
    };

    /// <summary>
    /// Maps LaundryProcessingLog to ProcessingLogResponse with processed by name
    /// </summary>
    public static ProcessingLogResponse ToDto(
        this LaundryProcessingLog log,
        string? processedFirstName,
        string? processedLastName)
    {
        var dto = log.ToDto();
        if (!string.IsNullOrWhiteSpace(processedFirstName) || !string.IsNullOrWhiteSpace(processedLastName))
        {
            dto.ProcessedByName = string.Join(" ", new[] { processedFirstName, processedLastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
        }
        return dto;
    }

    /// <summary>
    /// Maps LaundryRequest to LaundryRequestDetailsResponse with full details
    /// </summary>
    public static LaundryRequestDetailsResponse ToDetailsDto(
        this LaundryRequest request,
        List<LaundryItem>? items = null,
        List<LaundryProcessingLog>? processingLogs = null) => new()
        {
            Id = request.Id,
            HotelId = request.HotelId,
            RoomId = request.RoomId,
            RoomNumber = null,
            RequestedBy = request.RequestedBy,
            ServiceType = request.ServiceType,
            ExpressOption = request.ExpressOption,
            Status = request.Status,
            PickupScheduledFor = request.PickupScheduledFor,
            DeliveryScheduledFor = request.DeliveryScheduledFor,
            PickupCompletedAt = request.PickupCompletedAt,
            DeliveryCompletedAt = request.DeliveryCompletedAt,
            AssignedToUserId = request.AssignedToUserId,
            AssignedToUserName = null,
            SpecialCareInstructions = request.SpecialCareInstructions,
            TotalItems = request.TotalItems,
            DeclaredValue = request.DeclaredValue,
            HasGuestSignature = !string.IsNullOrEmpty(request.GuestSignature),
            GuestSignatureAt = request.GuestSignatureAt,
            Notes = request.Notes,
            Items = items?.Select(i => i.ToDto()).ToList() ?? new List<LaundryItemResponse>(),
            ProcessingLogs = processingLogs?.Select(l => l.ToDto()).ToList() ?? new List<ProcessingLogResponse>(),
            CreatedAt = request.CreatedAt,
            UpdatedAt = request.UpdatedAt
        };

    /// <summary>
    /// Maps LaundryRequest to details response with room number populated
    /// </summary>
    public static LaundryRequestDetailsResponse ToDetailsDto(
        this LaundryRequest request,
        string? roomNumber,
        List<LaundryItem>? items = null,
        List<LaundryProcessingLog>? processingLogs = null)
    {
        var dto = request.ToDetailsDto(items, processingLogs);
        dto.RoomNumber = roomNumber;
        return dto;
    }

    /// <summary>
    /// Maps to details response including room number and assigned user name
    /// </summary>
    public static LaundryRequestDetailsResponse ToDetailsDto(
        this LaundryRequest request,
        string? roomNumber,
        string? assignedFirstName,
        string? assignedLastName,
        List<LaundryItem>? items = null,
        List<LaundryProcessingLog>? processingLogs = null)
    {
        var dto = request.ToDetailsDto(roomNumber, items, processingLogs);
        if (!string.IsNullOrWhiteSpace(assignedFirstName) || !string.IsNullOrWhiteSpace(assignedLastName))
        {
            dto.AssignedToUserName = string.Join(" ", new[] { assignedFirstName, assignedLastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
        }
        return dto;
    }

    /// <summary>
    /// Maps LaundryRequest to ProcessingQueueResponse for staff dashboard
    /// </summary>
    public static ProcessingQueueResponse ToQueueDto(this LaundryRequest request) => new()
    {
        Id = request.Id,
        RoomId = request.RoomId,
        RoomNumber = null,
        ServiceType = request.ServiceType,
        ExpressOption = request.ExpressOption,
        Status = request.Status,
        PickupScheduledFor = request.PickupScheduledFor,
        DeliveryScheduledFor = request.DeliveryScheduledFor,
        PickupCompletedAt = request.PickupCompletedAt,
        AssignedToUserId = request.AssignedToUserId,
        AssignedToUserName = null,
        TotalItems = request.TotalItems,
        ItemsWithSpecialCare = request.Items?.Count(i => i.RequiresSpecialCare) ?? 0,
        IsExpress = request.ExpressOption == LaundryExpressOption.TwoHour || request.ExpressOption == LaundryExpressOption.SameDay,
        IsOverdue = request.DeliveryScheduledFor.HasValue && request.DeliveryScheduledFor.Value < DateTime.UtcNow && request.Status != LaundryRequestStatus.Delivered,
        CreatedAt = request.CreatedAt
    };

    /// <summary>
    /// Maps ProcessingQueueResponse with room number and assigned user name
    /// </summary>
    public static ProcessingQueueResponse ToQueueDto(
        this LaundryRequest request,
        string? roomNumber,
        string? assignedFirstName,
        string? assignedLastName)
    {
        var dto = request.ToQueueDto();
        dto.RoomNumber = roomNumber;
        if (!string.IsNullOrWhiteSpace(assignedFirstName) || !string.IsNullOrWhiteSpace(assignedLastName))
        {
            dto.AssignedToUserName = string.Join(" ", new[] { assignedFirstName, assignedLastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
        }
        return dto;
    }

    // ==================== Request to Entity Mappers ====================

    /// <summary>
    /// Maps CreateLaundryRequestRequest to LaundryRequest entity
    /// </summary>
    public static LaundryRequest ToEntity(
        this CreateLaundryRequestRequest request,
        Guid hotelId,
        Guid tenantId,
        Guid userId)
    {
        var totalItems = request.Items.Sum(i => i.Quantity);
        var totalDeclaredValue = request.Items.Sum(i => i.DeclaredValue * i.Quantity);

        // Calculate delivery time based on express option and special care requirements
        var deliveryScheduledFor = CalculateDeliveryTime(
            request.PickupScheduledFor,
            request.ExpressOption,
            request.Items.Any(i => i.RequiresSpecialCare));

        return new LaundryRequest
        {
            Id = Guid.NewGuid(),
            HotelId = hotelId,
            RoomId = request.RoomId,
            RequestedBy = userId,
            ServiceType = request.ServiceType,
            ExpressOption = request.ExpressOption,
            Status = LaundryRequestStatus.Pending,
            PickupScheduledFor = request.PickupScheduledFor,
            DeliveryScheduledFor = deliveryScheduledFor,
            SpecialCareInstructions = request.SpecialCareInstructions,
            TotalItems = totalItems,
            DeclaredValue = totalDeclaredValue,
            Notes = request.Notes,
            TenantId = tenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = userId
        };
    }

    /// <summary>
    /// Maps LaundryItemRequest to LaundryItem entity
    /// </summary>
    public static LaundryItem ToEntity(
        this LaundryItemRequest itemRequest,
        Guid laundryRequestId,
        Guid tenantId,
        Guid userId)
    {
        return new LaundryItem
        {
            Id = Guid.NewGuid(),
            LaundryRequestId = laundryRequestId,
            ItemName = itemRequest.ItemName,
            ItemType = itemRequest.ItemType,
            Quantity = itemRequest.Quantity,
            RequiresSpecialCare = itemRequest.RequiresSpecialCare,
            DeclaredValue = itemRequest.DeclaredValue,
            Status = LaundryItemStatus.Pending,
            Notes = itemRequest.Notes,
            TenantId = tenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = userId
        };
    }

    /// <summary>
    /// Calculates delivery time based on pickup time, express option, and special care requirements
    /// </summary>
    private static DateTime? CalculateDeliveryTime(
        DateTime? pickupScheduledFor,
        LaundryExpressOption expressOption,
        bool hasSpecialCareItems)
    {
        if (!pickupScheduledFor.HasValue)
            return null;

        var deliveryTime = expressOption switch
        {
            LaundryExpressOption.TwoHour => pickupScheduledFor.Value.AddHours(2),
            LaundryExpressOption.SameDay => pickupScheduledFor.Value.Date.AddHours(18), // 6 PM same day
            LaundryExpressOption.NextDay => pickupScheduledFor.Value.Date.AddDays(1).AddHours(14), // 2 PM next day
            _ => pickupScheduledFor.Value.Date.AddDays(2).AddHours(14) // 2 PM, 2 days later for standard
        };

        // Add 48 hours for special care items
        if (hasSpecialCareItems)
        {
            deliveryTime = deliveryTime.AddHours(48);
        }

        return deliveryTime;
    }
}

