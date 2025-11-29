using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common.Interfaces;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Laundry.Abstractions;
using RoomixOS.Application.Maintenance.Abstractions;
using RoomixOS.Application.Housekeeping.Abstractions;
using RoomixOS.Application.Transport.Abstractions;
using RoomixOS.Domain.Auth.Constants;

namespace RoomixOS.Application.Common.Services;

/// <summary>
/// Service for validating hotel ownership and existence with role-based access control
/// </summary>
public sealed class HotelValidationService : IHotelValidationService
{
    private readonly IHotelsReadDbContext _hotelsRead;
    private readonly ICurrentUserContext _currentUser;
    private readonly IAuthReadDbContext _authRead;
    private readonly ILaundryReadDbContext _laundryRead;
    private readonly IMaintenanceReadDbContext _maintenanceRead;
    private readonly IHousekeepingReadDbContext _housekeepingRead;
    private readonly ITransportReadDbContext _transportRead;
    private readonly ILogger<HotelValidationService> _logger;

    public HotelValidationService(
        IHotelsReadDbContext hotelsRead,
        ICurrentUserContext currentUser,
        IAuthReadDbContext authRead,
        ILaundryReadDbContext laundryRead,
        IMaintenanceReadDbContext maintenanceRead,
        IHousekeepingReadDbContext housekeepingRead,
        ITransportReadDbContext transportRead,
        ILogger<HotelValidationService> logger)
    {
        _hotelsRead = hotelsRead;
        _currentUser = currentUser;
        _authRead = authRead;
        _laundryRead = laundryRead;
        _maintenanceRead = maintenanceRead;
        _housekeepingRead = housekeepingRead;
        _transportRead = transportRead;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<Result> ValidateHotelOwnershipAsync(Guid hotelId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUser.TenantId;
        return await ValidateHotelOwnershipAsync(hotelId, tenantId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Result> ValidateHotelOwnershipAsync(Guid hotelId, Guid tenantId, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Validating hotel ownership: HotelId={HotelId}, TenantId={TenantId}, UserId={UserId}",
            hotelId, tenantId, _currentUser.UserId);

        // Step 1: Verify hotel exists and belongs to tenant
        var hotel = await _hotelsRead.Hotels
            .FirstOrDefaultAsync(h => h.Id == hotelId && h.TenantId == tenantId, cancellationToken);

        if (hotel == null)
        {
            _logger.LogWarning("Hotel validation failed: HotelId={HotelId}, TenantId={TenantId}", hotelId, tenantId);
            return Result.NotFound($"Hotel {hotelId} not found or does not belong to tenant {tenantId}");
        }

        // Step 2: Check if user has tenant-level roles (can access all hotels in tenant)
        var hasTenantLevelRole = _currentUser.HasAnyRole(RoleNames.TenantLevelRoles);
        if (hasTenantLevelRole)
        {
            _logger.LogDebug("Hotel validation successful (tenant-level role): HotelId={HotelId}, UserId={UserId}",
                hotelId, _currentUser.UserId);
            return Result.Success();
        }

        // Step 3: For hotel-level users, validate hotel assignment
        var userHotelId = await GetUserAssignedHotelIdAsync(_currentUser.UserId, cancellationToken);
        if (userHotelId.HasValue)
        {
            if (userHotelId.Value == hotelId)
            {
                _logger.LogDebug("Hotel validation successful (hotel-level user): HotelId={HotelId}, UserId={UserId}",
                    hotelId, _currentUser.UserId);
                return Result.Success();
            }
            else
            {
                _logger.LogWarning("Hotel validation failed: User {UserId} assigned to hotel {UserHotelId} attempted to access hotel {HotelId}",
                    _currentUser.UserId, userHotelId.Value, hotelId);
                return Result.Forbidden($"You do not have access to hotel {hotelId}. You are assigned to hotel {userHotelId.Value}.");
            }
        }

        // Step 4: Fallback: Check JWT claim hotelId (for session-based hotel selection)
        if (_currentUser.HotelId.HasValue && _currentUser.HotelId.Value == hotelId)
        {
            _logger.LogDebug("Hotel validation successful (JWT claim): HotelId={HotelId}, UserId={UserId}",
                hotelId, _currentUser.UserId);
            return Result.Success();
        }

        // Step 5: Check if user has assigned work in this hotel (for staff members)
        var hasAssignedWork = await CheckUserHasAssignedWorkAsync(hotelId, _currentUser.UserId, cancellationToken);
        if (hasAssignedWork)
        {
            _logger.LogDebug("Hotel validation successful (assigned work): HotelId={HotelId}, UserId={UserId}",
                hotelId, _currentUser.UserId);
            return Result.Success();
        }

        // Step 6: If user has no hotel assignment or assigned work, deny access
        _logger.LogWarning("Hotel validation failed: User {UserId} has no hotel assignment or assigned work for hotel {HotelId}",
            _currentUser.UserId, hotelId);
        return Result.Forbidden($"You do not have access to hotel {hotelId}. Please contact your administrator.");
    }

    /// <summary>
    /// Checks if the user has any assigned work (requests) in the specified hotel
    /// </summary>
    private async Task<bool> CheckUserHasAssignedWorkAsync(Guid hotelId, Guid userId, CancellationToken cancellationToken)
    {
        // Check laundry requests
        var hasLaundryWork = await _laundryRead.LaundryRequests
            .AnyAsync(r => r.HotelId == hotelId && r.AssignedToUserId == userId, cancellationToken);

        if (hasLaundryWork)
        {
            _logger.LogDebug("User {UserId} has assigned laundry work in hotel {HotelId}", userId, hotelId);
            return true;
        }

        // Check maintenance requests
        var hasMaintenanceWork = await _maintenanceRead.MaintenanceRequests
            .AnyAsync(r => r.HotelId == hotelId && r.AssignedToUserId == userId, cancellationToken);

        if (hasMaintenanceWork)
        {
            _logger.LogDebug("User {UserId} has assigned maintenance work in hotel {HotelId}", userId, hotelId);
            return true;
        }

        // Check housekeeping requests
        var hasHousekeepingWork = await _housekeepingRead.HousekeepingRequests
            .AnyAsync(r => r.HotelId == hotelId && r.AssignedToUserId == userId, cancellationToken);

        if (hasHousekeepingWork)
        {
            _logger.LogDebug("User {UserId} has assigned housekeeping work in hotel {HotelId}", userId, hotelId);
            return true;
        }

        // Check transport requests
        var hasTransportWork = await _transportRead.TransportRequests
            .AnyAsync(r => r.HotelId == hotelId && r.AssignedToDriverId == userId, cancellationToken);

        if (hasTransportWork)
        {
            _logger.LogDebug("User {UserId} has assigned transport work in hotel {HotelId}", userId, hotelId);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Gets the hotel ID assigned to a user from their User entity
    /// </summary>
    private async Task<Guid?> GetUserAssignedHotelIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await _authRead.Users
            .Where(u => u.Id == userId)
            .Select(u => u.HotelId)
            .FirstOrDefaultAsync(cancellationToken);

        return user;
    }
}
