using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.Hotels.Extensions;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Application.Common;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Application.Hotels.Services;

/// <summary>
/// Service implementation for room availability management operations
/// </summary>
public class RoomAvailabilityService : IRoomAvailabilityService
{
    private readonly IGuestExperienceReadDbContext _readDbContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<RoomAvailabilityService> _logger;

    public RoomAvailabilityService(
        IGuestExperienceReadDbContext readDbContext,
        ICurrentUserContext currentUserContext,
        ILogger<RoomAvailabilityService> logger)
    {
        _readDbContext = readDbContext;
        _currentUserContext = currentUserContext;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<Result<bool>> IsRoomAvailableAsync(Guid hotelId, Guid roomId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            _logger.LogError("Tenant context not available");
            return Result<bool>.Failure("Tenant context not available");
        }

        var existingGuest = await _readDbContext.Guests
            .FirstOrDefaultAsync(g => g.TenantId == tenantId && 
                                g.HotelId == hotelId && 
                                g.RoomId == roomId && 
                                g.IsCheckedIn && 
                                g.Status == GuestStatus.CheckedIn && 
                                g.DeletedAt == null, cancellationToken);

        return Result<bool>.Success(existingGuest == null);
    }

    /// <inheritdoc />
    public async Task<Result<bool>> IsRoomAvailableForDatesAsync(Guid hotelId, Guid roomId, DateTime checkInDate, DateTime checkOutDate, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            _logger.LogError("Tenant context not available");
            return Result<bool>.Failure("Tenant context not available");
        }

        var existingGuest = await _readDbContext.Guests
            .FirstOrDefaultAsync(g => g.TenantId == tenantId && 
                                g.HotelId == hotelId && 
                                g.RoomId == roomId && 
                                g.IsCheckedIn && 
                                g.Status == GuestStatus.CheckedIn && 
                                g.DeletedAt == null &&
                                // Check for date overlap: new check-in starts before existing checkout AND new checkout ends after existing check-in
                                checkInDate < g.CheckOutDate && 
                                checkOutDate > g.CheckInDate, cancellationToken);

        return Result<bool>.Success(existingGuest == null);
    }

    /// <inheritdoc />
    public async Task<Result<GuestResponse?>> GetCurrentRoomGuestAsync(Guid hotelId, Guid roomId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        if (tenantId == Guid.Empty)
        {
            _logger.LogError("Tenant context not available");
            return Result<GuestResponse?>.Failure("Tenant context not available");
        }

        var existingGuest = await _readDbContext.Guests
            .FirstOrDefaultAsync(g => g.TenantId == tenantId && 
                                g.HotelId == hotelId && 
                                g.RoomId == roomId && 
                                g.IsCheckedIn && 
                                g.Status == GuestStatus.CheckedIn && 
                                g.DeletedAt == null, cancellationToken);

        return Result<GuestResponse?>.Success(existingGuest?.ToGuestResponse());
    }
}
