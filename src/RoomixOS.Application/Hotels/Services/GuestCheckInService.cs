using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Application.Hotels.Extensions;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Application.Common;
using RoomixOS.Application.Common.Helpers;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;
using RoomixOS.Domain.Hotels.Entities;
using System.Linq;

namespace RoomixOS.Application.Hotels.Services;

/// <summary>
/// Service implementation for guest check-in management operations
/// </summary>
public class GuestCheckInService : IGuestCheckInService
{
    private readonly IGuestExperienceReadDbContext _readDbContext;
    private readonly IGuestExperienceWriteDbContext _writeDbContext;
    private readonly IHotelsReadDbContext _hotelsReadDbContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IRoomAvailabilityService _roomAvailabilityService;
    private readonly IPinResetLogService _pinResetLogService;
    private readonly ILogger<GuestCheckInService> _logger;

    public GuestCheckInService(
        IGuestExperienceReadDbContext readDbContext,
        IGuestExperienceWriteDbContext writeDbContext,
        IHotelsReadDbContext hotelsReadDbContext,
        ICurrentUserContext currentUserContext,
        IRoomAvailabilityService roomAvailabilityService,
        IPinResetLogService pinResetLogService,
        ILogger<GuestCheckInService> logger)
    {
        _readDbContext = readDbContext;
        _writeDbContext = writeDbContext;
        _hotelsReadDbContext = hotelsReadDbContext;
        _currentUserContext = currentUserContext;
        _roomAvailabilityService = roomAvailabilityService;
        _pinResetLogService = pinResetLogService;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<Result<GuestResponse>> CheckInGuestAsync(CheckInGuestRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<GuestResponse>.Failure("Tenant context not available");
        }

        // Check if room is already allocated to a guest with overlapping dates
        var existingGuest = await _readDbContext.Guests
            .FirstOrDefaultAsync(g => g.TenantId == tenantId &&
                                g.HotelId == request.HotelId &&
                                g.RoomId == request.RoomId &&
                                g.IsCheckedIn &&
                                g.Status == GuestStatus.CheckedIn &&
                                g.DeletedAt == null &&
                                // Check for date overlap: new check-in starts before existing checkout AND new checkout ends after existing check-in
                                request.CheckInDate < g.CheckOutDate &&
                                request.CheckOutDate > g.CheckInDate, cancellationToken);

        if (existingGuest != null)
        {
            return Result<GuestResponse>.Failure($"Room {existingGuest.RoomNumber} is already allocated to guest {existingGuest.FirstName} {existingGuest.LastName} from {existingGuest.CheckInDate:yyyy-MM-dd} to {existingGuest.CheckOutDate:yyyy-MM-dd}. Please check out the current guest or choose different dates before checking in a new one.");
        }

        // Generate PIN code
        var pinCode = GuestExperienceHelper.GeneratePinCode();

        // Create guest record using mapper
        var guest = request.ToEntity(tenantId, pinCode);

        _writeDbContext.Guests.Add(guest);
        await _writeDbContext.SaveChangesAsync(cancellationToken);

        // Get room number for logging
        var room = await _hotelsReadDbContext.Rooms.FirstOrDefaultAsync(r => r.Id == request.RoomId, cancellationToken);
        var roomNumber = room?.Number ?? "Unknown";

        // Log temporary PIN generation during check-in
        await _pinResetLogService.LogPinResetAsync(new PinResetLogEntry
        {
            HotelId = request.HotelId,
            GuestId = guest.Id,
            RoomNumber = roomNumber,
            ResetType = PinResetType.TemporaryPinGenerated,
            ResetBy = _currentUserContext.FullName ?? "System",
            ResetByUserId = _currentUserContext.UserId,
            IsTemporaryPin = true,
            Success = true,
            Metadata = new Dictionary<string, object>
            {
                { "CheckInDate", request.CheckInDate },
                { "CheckOutDate", request.CheckOutDate }
            }
        }, cancellationToken);

        _logger.LogInformation("Guest {GuestId} checked in to room {RoomNumber}", guest.Id, request.RoomId);

        return Result<GuestResponse>.Created(guest.ToGuestResponse());
    }

    /// <inheritdoc />
    public async Task<Result<GuestResponse>> CheckOutGuestAsync(Guid guestId, CancellationToken cancellationToken = default)
    {
        var guest = await _writeDbContext.Guests.FirstOrDefaultAsync(g => g.Id == guestId, cancellationToken);
        if (guest == null)
        {
            return Result<GuestResponse>.Failure("Guest not found");
        }

        guest.IsCheckedIn = false;
        guest.Status = GuestStatus.CheckedOut;
        guest.CheckOutDate = DateTime.UtcNow;
        guest.CheckinPin = string.Empty;
        await _writeDbContext.SaveChangesAsync(cancellationToken);

        return Result<GuestResponse>.Success(guest.ToGuestResponse());
    }

    /// <inheritdoc />
    public async Task<Result<ResetPinResponse>> ResetGuestPinAsync(Guid guestId, ResetGuestPinRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<ResetPinResponse>.Failure("Tenant context not available");
        }

        var guest = await _writeDbContext.Guests
            .FirstOrDefaultAsync(g => g.Id == guestId && g.TenantId == tenantId, cancellationToken);

        if (guest == null)
        {
            return Result<ResetPinResponse>.Failure("Guest not found");
        }

        if (!guest.IsCheckedIn)
        {
            return Result<ResetPinResponse>.Failure("Guest is not checked in");
        }

        // Generate new PIN code
        var newPinCode = GuestExperienceHelper.GeneratePinCode();

        // Update guest PIN
        guest.CheckinPin = newPinCode;
        guest.IsTemporaryPin = true; // Temporary PIN must be reset by guest
        guest.UpdatedAt = DateTime.UtcNow;

        await _writeDbContext.SaveChangesAsync(cancellationToken);

        var staffName = _currentUserContext.FullName ?? "Unknown";
        var reason = string.IsNullOrWhiteSpace(request.Reason) ? "PIN reset by staff" : request.Reason;
        
        // Log PIN reset operation
        await _pinResetLogService.LogPinResetAsync(new PinResetLogEntry
        {
            HotelId = guest.HotelId,
            GuestId = guestId,
            RoomNumber = guest.RoomNumber,
            ResetType = PinResetType.StaffInitiated,
            ResetBy = staffName,
            ResetByUserId = _currentUserContext.UserId,
            Reason = reason,
            IsTemporaryPin = true,
            Success = true
        }, cancellationToken);

        _logger.LogInformation(
            "PIN reset for guest {GuestId} by {StaffName}. Reason: {Reason}, ResetType: {ResetType}, IsTemporaryPin: {IsTemporaryPin}",
            guestId, staffName, reason, PinResetType.StaffInitiated, true);

        return Result<ResetPinResponse>.Success(new ResetPinResponse
        {
            GuestId = guestId,
            NewPinCode = newPinCode,
            IsTemporaryPin = true
        });
    }

    /// <inheritdoc />
    public async Task<Result<GuestResponse>> ExtendGuestStayAsync(Guid guestId, ExtendStayRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<GuestResponse>.Failure("Tenant context not available");
        }

        var guest = await _writeDbContext.Guests
            .FirstOrDefaultAsync(g => g.Id == guestId && g.TenantId == tenantId, cancellationToken);

        if (guest == null)
        {
            return Result<GuestResponse>.Failure("Guest not found");
        }

        if (!guest.IsCheckedIn)
        {
            return Result<GuestResponse>.Failure("Guest is not checked in");
        }

        // Validate new checkout date is after current checkout date
        if (request.NewCheckOutDate <= guest.CheckOutDate)
        {
            return Result<GuestResponse>.Failure("New checkout date must be after the current checkout date");
        }

        // Check room availability for extended dates (excluding current guest)
        var availabilityResult = await _roomAvailabilityService.IsRoomAvailableForDatesAsync(
            guest.HotelId,
            guest.RoomId,
            guest.CheckInDate,
            request.NewCheckOutDate,
            cancellationToken);

        if (!availabilityResult.IsSuccess || !availabilityResult.Value)
        {
            // Room might be available if we exclude current guest, let's check more carefully
            var conflictingGuest = await _readDbContext.Guests
                .FirstOrDefaultAsync(g => g.TenantId == tenantId &&
                                    g.HotelId == guest.HotelId &&
                                    g.RoomId == guest.RoomId &&
                                    g.Id != guestId &&
                                    g.IsCheckedIn &&
                                    g.Status == GuestStatus.CheckedIn &&
                                    g.DeletedAt == null &&
                                    guest.CheckInDate < g.CheckOutDate &&
                                    request.NewCheckOutDate > g.CheckInDate, cancellationToken);

            if (conflictingGuest != null)
            {
                return Result<GuestResponse>.Failure($"Room is already allocated to another guest from {conflictingGuest.CheckInDate:yyyy-MM-dd} to {conflictingGuest.CheckOutDate:yyyy-MM-dd}");
            }
        }

        // Update checkout date
        guest.CheckOutDate = DateTime.SpecifyKind(request.NewCheckOutDate, DateTimeKind.Utc);
        guest.UpdatedAt = DateTime.UtcNow;

        await _writeDbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Stay extended for guest {GuestId} to {NewCheckOutDate}", guestId, request.NewCheckOutDate);

        return Result<GuestResponse>.Success(guest.ToGuestResponse());
    }

    /// <inheritdoc />
    public async Task<Result<GuestResponse>> EarlyCheckoutGuestAsync(Guid guestId, EarlyCheckoutRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<GuestResponse>.Failure("Tenant context not available");
        }

        var guest = await _writeDbContext.Guests
            .FirstOrDefaultAsync(g => g.Id == guestId && g.TenantId == tenantId, cancellationToken);

        if (guest == null)
        {
            return Result<GuestResponse>.Failure("Guest not found");
        }

        if (!guest.IsCheckedIn)
        {
            return Result<GuestResponse>.Failure("Guest is not checked in");
        }

        // Validate checkout is at least 1 day before scheduled checkout (per requirement: "2-3 days early")
        var daysUntilCheckout = (guest.CheckOutDate - DateTime.UtcNow).TotalDays;
        if (daysUntilCheckout < 1)
        {
            return Result<GuestResponse>.Failure("Early checkout must be at least 1 day before scheduled checkout date");
        }

        // Perform early checkout
        guest.IsCheckedIn = false;
        guest.Status = GuestStatus.CheckedOut;
        guest.CheckOutDate = DateTime.UtcNow;
        guest.CheckinPin = string.Empty;
        guest.IsTemporaryPin = false; // Clear temporary PIN flag
        guest.UpdatedAt = DateTime.UtcNow;

        await _writeDbContext.SaveChangesAsync(cancellationToken);

        var reason = string.IsNullOrWhiteSpace(request.Reason) ? "Early checkout" : request.Reason;
        _logger.LogInformation("Early checkout for guest {GuestId}. Reason: {Reason}", guestId, reason);

        return Result<GuestResponse>.Success(guest.ToGuestResponse());
    }

    /// <inheritdoc />
    public async Task<Result<PagedGuestListResponse>> GetGuestsAsync(Guid hotelId, GetGuestsRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            return Result<PagedGuestListResponse>.Failure("Tenant context not available");
        }

        // Build query
        var query = _readDbContext.Guests
            .Where(g => g.TenantId == tenantId && g.HotelId == hotelId && g.DeletedAt == null);

        // Apply filters
        if (request.Status.HasValue)
        {
            query = query.Where(g => g.Status == request.Status.Value);
        }

        if (request.RoomId.HasValue)
        {
            query = query.Where(g => g.RoomId == request.RoomId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLowerInvariant();
            query = query.Where(g =>
                (g.FirstName != null && g.FirstName.ToLower().Contains(searchTerm)) ||
                (g.LastName != null && g.LastName.ToLower().Contains(searchTerm)) ||
                (g.Email != null && g.Email.ToLower().Contains(searchTerm)) ||
                (g.PhoneNumber != null && g.PhoneNumber.Contains(searchTerm)));
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync(cancellationToken);

        // Apply pagination
        var guests = await query
            .OrderByDescending(g => g.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        // Load rooms separately to maintain schema isolation (no cross-schema FK)
        var roomIds = guests.Select(g => g.RoomId).Distinct().ToList();
        Dictionary<Guid, Room> rooms;
        if (roomIds.Any())
        {
            rooms = await _hotelsReadDbContext.Rooms
                .Where(r => roomIds.Contains(r.Id))
                .ToDictionaryAsync(r => r.Id, cancellationToken);
        }
        else
        {
            rooms = new Dictionary<Guid, Room>();
        }

        // Map to response DTOs with room numbers (excludes PIN for security)
        var guestListItems = guests.Select(g =>
        {
            var response = g.ToGuestListResponse();
            // Populate room number from Hotels schema via manual lookup
            if (rooms.TryGetValue(g.RoomId, out var room))
            {
                response.RoomNumber = room.Number;
            }
            return response;
        }).ToList();

        return Result<PagedGuestListResponse>.Success(new PagedGuestListResponse
        {
            Items = guestListItems,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        });
    }

}
