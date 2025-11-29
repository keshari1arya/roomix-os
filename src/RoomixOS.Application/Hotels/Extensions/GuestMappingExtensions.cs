using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Application.Hotels.Extensions;

/// <summary>
/// Extension methods for mapping guest entities to DTOs
/// </summary>
public static class GuestMappingExtensions
{
    /// <summary>
    /// Converts Guest entity to GuestResponse
    /// </summary>
    public static GuestResponse ToGuestResponse(this Guest guest)
    {
        return new GuestResponse
        {
            Id = guest.Id,
            FirstName = guest.FirstName ?? string.Empty,
            LastName = guest.LastName ?? string.Empty,
            Email = guest.Email,
            PhoneNumber = guest.PhoneNumber,
            HotelId = guest.HotelId,
            RoomId = guest.RoomId,
            RoomNumber = guest.RoomNumber,
            CheckInDate = guest.CheckInDate,
            CheckOutDate = guest.CheckOutDate,
            GuestCount = guest.GuestCount,
            SpecialPreferences = guest.SpecialPreferences,
            SpecialRequests = guest.SpecialRequests,
            Status = guest.Status,
            IsCheckedIn = guest.IsCheckedIn,
            CheckinPin = guest.CheckinPin,
            IsTemporaryPin = guest.IsTemporaryPin,
            CreatedAt = guest.CreatedAt,
            UpdatedAt = guest.UpdatedAt
        };
    }

    /// <summary>
    /// Converts Guest entity to GuestListResponse (excludes PIN for security)
    /// </summary>
    public static GuestListResponse ToGuestListResponse(this Guest guest)
    {
        return new GuestListResponse
        {
            Id = guest.Id,
            FirstName = guest.FirstName ?? string.Empty,
            LastName = guest.LastName ?? string.Empty,
            Email = guest.Email,
            PhoneNumber = guest.PhoneNumber,
            HotelId = guest.HotelId,
            RoomId = guest.RoomId,
            RoomNumber = guest.RoomNumber, // Room number should be populated via manual lookup in service layer
            CheckInDate = guest.CheckInDate,
            CheckOutDate = guest.CheckOutDate,
            GuestCount = guest.GuestCount,
            Status = guest.Status,
            IsCheckedIn = guest.IsCheckedIn,
            IsTemporaryPin = guest.IsTemporaryPin,
            CreatedAt = guest.CreatedAt,
            UpdatedAt = guest.UpdatedAt
        };
    }

    /// <summary>
    /// Creates a new Guest entity from CheckInGuestRequest
    /// </summary>
    /// <param name="request">Check-in request</param>
    /// <param name="tenantId">Tenant ID</param>
    /// <param name="pinCode">Generated PIN code</param>
    /// <returns>New Guest entity</returns>
    public static Guest ToEntity(this CheckInGuestRequest request, Guid tenantId, string pinCode)
    {
        return new Guest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email?.ToLowerInvariant(),
            PhoneNumber = request.PhoneNumber,
            HotelId = request.HotelId,
            RoomId = request.RoomId,
            RoomNumber = string.Empty, // Room number is not needed for the guest check-in remove it from entity
            CheckInDate = DateTime.SpecifyKind(request.CheckInDate, DateTimeKind.Utc),
            CheckOutDate = DateTime.SpecifyKind(request.CheckOutDate, DateTimeKind.Utc),
            GuestCount = request.GuestCount,
            SpecialPreferences = request.SpecialPreferences,
            SpecialRequests = request.SpecialRequests,
            Status = GuestStatus.CheckedIn,
            IsCheckedIn = true,
            CreatedAt = DateTime.UtcNow,
            CheckinPin = pinCode,
            IsTemporaryPin = true // Temporary PIN must be reset by guest
        };
    }
}


