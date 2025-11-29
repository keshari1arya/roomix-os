using RoomixOS.Application.Common.Helpers;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;
using System.Text.Json;

namespace RoomixOS.Application.GuestExperience.Extensions;

/// <summary>
/// Mapping extensions for GuestExperience entities and DTOs
/// </summary>
public static class GuestExperienceMappingExtensions
{
    // GuestSession mappings
    public static GuestLoginSessionResponse ToGuestLoginSessionResponse(this GuestLoginSession session, bool includeGuest = false)
    {
        return new GuestLoginSessionResponse
        {
            Id = session.Id,
            GuestId = session.GuestId,
            RoomNumber = session.RoomNumber,
            CreatedAt = session.CreatedAt,
            ExpiresAt = session.ExpiresAt,
            LastAccessedAt = session.LastAccessedAt,
            Status = session.Status,
            DeviceType = session.DeviceType,
            ServiceRequestCount = session.ServiceRequestCount,
            IsActive = session.IsActive,
            IsTerminated = session.IsTerminated,
            TerminationReason = session.TerminationReason,
            // Guest data is now handled by Hotels module
        };
    }

    // Collection mappings
    public static List<GuestLoginSessionResponse> ToGuestLoginSessionResponseList(this IEnumerable<GuestLoginSession> sessions, bool includeGuest = false)
    {
        return sessions.Select(x => x.ToGuestLoginSessionResponse(includeGuest)).ToList();
    }

    // Note: Guest response list mapping has been moved to Hotels module
    // See: src/RoomixOS.Application/Hotels/Extensions/GuestMappingExtensions.cs

    /// <summary>
    /// Creates a new GuestLoginSession entity
    /// </summary>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="guestId">Guest ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="roomNumber">Room number</param>
    /// <param name="generatedBy">User who generated the session</param>
    /// <param name="qrCodeId">Optional QR code ID</param>
    /// <param name="pinCode">Optional custom PIN code (if not provided, generates a random one)</param>
    /// <returns>New GuestLoginSession entity</returns>
    public static GuestLoginSession CreateGuestLoginSession(
        Guid tenantId,
        Guid hotelId,
        Guid guestId,
        Guid roomId,
        string roomNumber,
        string generatedBy,
        string? qrCodeId = null,
        string? pinCode = null)
    {
        return new GuestLoginSession
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = hotelId,
            GuestId = guestId,
            RoomId = roomId,
            RoomNumber = roomNumber,
            QRCodeId = qrCodeId ?? string.Empty,
            PinCode = pinCode ?? GuestExperienceHelper.GeneratePinCode(),
            PinGeneratedAt = DateTime.UtcNow,
            PinGeneratedBy = generatedBy,
            PinExpiresAt = DateTime.UtcNow.AddDays(7), // PIN expires in 7 days
            IsPinActive = true,
            ExpiresAt = DateTime.UtcNow.AddMinutes(120), // 2 hours
            Status = SessionStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
    }

    // Service Request mappings
    public static ServiceRequestResponse ToServiceRequestResponse(this ServiceRequest serviceRequest)
    {
        return new ServiceRequestResponse
        {
            Id = serviceRequest.Id,
            HotelId = serviceRequest.HotelId,
            GuestId = serviceRequest.GuestId,
            GuestSessionId = serviceRequest.GuestSessionId,
            RoomNumber = serviceRequest.RoomNumber,
            Type = serviceRequest.Type,
            Title = serviceRequest.Title,
            Description = serviceRequest.Description,
            Status = serviceRequest.Status,
            Priority = serviceRequest.Priority,
            AssignedToStaffId = serviceRequest.AssignedToStaffId,
            AssignedToStaffName = null, // Will be populated by service layer
            AssignedAt = serviceRequest.AssignedAt,
            StartedAt = serviceRequest.StartedAt,
            CompletedAt = serviceRequest.CompletedAt,
            ExpectedCompletionAt = serviceRequest.ExpectedCompletionAt,
            EstimatedDurationMinutes = serviceRequest.EstimatedDurationMinutes,
            ActualDurationMinutes = serviceRequest.ActualDurationMinutes,
            SatisfactionRating = serviceRequest.SatisfactionRating,
            GuestFeedback = serviceRequest.GuestFeedback,
            StaffNotes = serviceRequest.StaffNotes,
            RequiresFollowUp = serviceRequest.RequiresFollowUp,
            FollowUpDate = serviceRequest.FollowUpDate,
            CancellationReason = serviceRequest.CancellationReason,
            IsUrgent = serviceRequest.IsUrgent,
            IsConfidential = serviceRequest.IsConfidential,
            IsActive = serviceRequest.Status != Domain.GuestExperience.Enums.ServiceRequestStatus.Completed && 
                       serviceRequest.Status != Domain.GuestExperience.Enums.ServiceRequestStatus.Cancelled,
            IsOverdue = serviceRequest.ExpectedCompletionAt.HasValue && 
                        DateTime.UtcNow > serviceRequest.ExpectedCompletionAt.Value && 
                        serviceRequest.Status != Domain.GuestExperience.Enums.ServiceRequestStatus.Completed && 
                        serviceRequest.Status != Domain.GuestExperience.Enums.ServiceRequestStatus.Cancelled,
            CreatedAt = serviceRequest.CreatedAt,
            UpdatedAt = serviceRequest.UpdatedAt,
            GuestName = serviceRequest.Guest != null ? 
                $"{serviceRequest.Guest.FirstName} {serviceRequest.Guest.LastName}".Trim() : null,
            GuestPhoneNumber = serviceRequest.Guest?.PhoneNumber,
            GuestEmail = serviceRequest.Guest?.Email,
            RecentUpdates = serviceRequest.Updates?
                .OrderByDescending(u => u.CreatedAt)
                .Take(5)
                .Select(u => u.ToServiceRequestUpdateResponse())
                .ToList() ?? new List<ServiceRequestUpdateResponse>()
        };
    }

    public static ServiceRequestUpdateResponse ToServiceRequestUpdateResponse(this ServiceRequestUpdate update)
    {
        return new ServiceRequestUpdateResponse
        {
            Id = update.Id,
            ServiceRequestId = update.ServiceRequestId,
            PreviousStatus = update.PreviousStatus,
            NewStatus = update.NewStatus,
            UpdatedByStaffId = update.UpdatedByStaffId,
            UpdatedByStaffName = null, // Will be populated by service layer
            Comments = update.Comments,
            IsGuestUpdate = update.IsGuestUpdate,
            IsSystemUpdate = update.IsSystemUpdate,
            CreatedAt = update.CreatedAt
        };
    }

    public static List<ServiceRequestResponse> ToServiceRequestResponseList(this IEnumerable<ServiceRequest> serviceRequests)
    {
        return serviceRequests.Select(x => x.ToServiceRequestResponse()).ToList();
    }

    // GuestLoginSession PIN mappings
    public static GuestPINResponse ToGuestPINResponse(this GuestLoginSession session)
    {
        return new GuestPINResponse
        {
            Id = session.Id,
            GuestId = session.GuestId,
            HotelId = session.HotelId,
            RoomId = session.RoomId,
            RoomNumber = session.RoomNumber,
            PinCode = session.PinCode,
            GeneratedAt = session.PinGeneratedAt,
            ExpiresAt = session.PinExpiresAt,
            IsActive = session.IsPinActive,
            GeneratedBy = session.PinGeneratedBy,
            UsageCount = session.PinUsageCount,
            LastUsedAt = session.PinLastUsedAt,
            LastUsedIpAddress = session.PinLastUsedIpAddress,
            Session = session.ToGuestLoginSessionResponse()
        };
    }

    // PIN Reset Log mappings
    /// <summary>
    /// Maps PinResetLogEntry to PinResetLog entity
    /// </summary>
    public static PinResetLog ToEntity(this PinResetLogEntry entry, Guid tenantId)
    {
        return new PinResetLog
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HotelId = entry.HotelId,
            GuestId = entry.GuestId,
            RoomNumber = entry.RoomNumber,
            ResetType = entry.ResetType,
            ResetBy = entry.ResetBy,
            ResetByUserId = entry.ResetByUserId,
            Reason = entry.Reason,
            IsTemporaryPin = entry.IsTemporaryPin,
            ResetAt = DateTime.UtcNow,
            IpAddress = entry.IpAddress,
            UserAgent = entry.UserAgent,
            DeviceType = entry.DeviceType,
            Success = entry.Success,
            ErrorMessage = entry.ErrorMessage,
            Metadata = entry.Metadata != null ? JsonSerializer.Serialize(entry.Metadata) : null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Maps PinResetLog entity to PinResetLogResponse
    /// </summary>
    public static PinResetLogResponse ToResponse(this PinResetLog log)
    {
        return new PinResetLogResponse
        {
            Id = log.Id,
            HotelId = log.HotelId,
            GuestId = log.GuestId,
            RoomNumber = log.RoomNumber,
            ResetType = log.ResetType,
            ResetBy = log.ResetBy,
            ResetByUserId = log.ResetByUserId,
            Reason = log.Reason,
            IsTemporaryPin = log.IsTemporaryPin,
            ResetAt = log.ResetAt,
            IpAddress = log.IpAddress,
            UserAgent = log.UserAgent,
            DeviceType = log.DeviceType,
            Success = log.Success,
            ErrorMessage = log.ErrorMessage,
            Metadata = log.Metadata,
            CreatedAt = log.CreatedAt
        };
    }

    /// <summary>
    /// Maps collection of PinResetLog entities to PinResetLogResponse list
    /// </summary>
    public static List<PinResetLogResponse> ToResponseList(this IEnumerable<PinResetLog> logs)
    {
        return logs.Select(log => log.ToResponse()).ToList();
    }
}
