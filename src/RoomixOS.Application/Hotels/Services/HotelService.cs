using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Common;
using RoomixOS.Application.Common.Extensions;
using RoomixOS.Application.Hotels.Extensions;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Domain.Hotels.Enums;
using RoomixOS.Domain.Tenant.Enums;
using RoomixOS.Application.Tenant.Interfaces;
using RoomixOS.Application.Auth.Abstractions;

namespace RoomixOS.Application.Hotels.Services;

/// <summary>
/// Service for hotel management operations
/// </summary>
public sealed class HotelService : IHotelService
{
    private readonly IAuthWriteDbContext _authWriteContext;
    private readonly IHotelsReadDbContext _readContext;
    private readonly IHotelsWriteDbContext _writeContext;
    private readonly ITenantService _tenantService;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IAssetService _assetService;
    private readonly ILogger<HotelService> _logger;

    public HotelService(
        IAuthWriteDbContext authWriteContext,
        IHotelsReadDbContext readContext,
        IHotelsWriteDbContext writeContext,
        ITenantService tenantService,
        ICurrentUserContext currentUserContext,
        IAssetService assetService,
        ILogger<HotelService> logger)
    {
        _authWriteContext = authWriteContext ?? throw new ArgumentNullException(nameof(authWriteContext));
        _readContext = readContext ?? throw new ArgumentNullException(nameof(readContext));
        _writeContext = writeContext ?? throw new ArgumentNullException(nameof(writeContext));
        _tenantService = tenantService ?? throw new ArgumentNullException(nameof(tenantService));
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));
        _assetService = assetService ?? throw new ArgumentNullException(nameof(assetService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result<HotelResponse>> CreateHotelAsync(CreateHotelRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        _logger.LogInformation("Creating hotel {Code} for tenant: {TenantId}", request.Code, tenantId);

        // Get tenant for onboarding progress update (subscription middleware validates access)
        var tenantResult = await _tenantService.GetTenantAsync(tenantId, cancellationToken);
        if (!tenantResult.IsSuccess)
        {
            return Result<HotelResponse>.Failure(tenantResult.Error!, tenantResult.ErrorCode);
        }
        var tenant = tenantResult.Value;

        // Check if hotel code already exists within the tenant
        var existingHotel = await _readContext.Hotels
            .FirstOrDefaultAsync(h => h.TenantId == tenantId && h.Code == request.Code.ToUpperInvariant(), cancellationToken);

        if (existingHotel != null)
        {
            _logger.LogWarning("Hotel code already exists: {Code} for tenant: {TenantId}", request.Code, tenantId);
            return Result<HotelResponse>.Conflict($"A hotel with code '{request.Code}' already exists in your hotel group(Tenant).");
        }

        // Create hotel entity
        var hotel = request.ToEntity(tenantId, userId);
        _writeContext.Hotels.Add(hotel);

        // if this hotel is first for tenant, mark as default in user preferences and update user's hotel ID
        var hotelCount = await _readContext.Hotels.CountAsync(h => h.TenantId == tenantId, cancellationToken);
        if (hotelCount == 0)
        {
            var userPreference = await _authWriteContext.UserPreferences
                .SingleOrDefaultAsync(up => up.UserId == userId, cancellationToken);
            if (userPreference != null)
            {
                userPreference.DefaultHotelId = hotel.Id;
            }

            // Also update the user's hotel ID for JWT token context
            var user = await _authWriteContext.Users
                .SingleOrDefaultAsync(u => u.Id == userId, cancellationToken);
            if (user != null)
            {
                user.HotelId = hotel.Id;
            }
        }
        await _writeContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created hotel with ID: {HotelId}", hotel.Id);

        // Promote temporary assets to permanent storage
        await PromoteHotelAssetsAsync(hotel, cancellationToken);

        // Update tenant onboarding progress if this is their first hotel
        if (tenant!.Status == TenantStatus.PendingHotels)
        {
            var updateResult = await _tenantService.UpdateOnboardingProgressAsync(tenantId, 75, cancellationToken);
            if (!updateResult.IsSuccess)
            {
                _logger.LogWarning("Failed to update tenant onboarding progress: {Error}", updateResult.Error);
                // Continue with hotel creation even if tenant update fails
            }
            else
            {
                _logger.LogInformation("Updated tenant onboarding progress to: 75%");
            }
        }

        var response = await hotel.ToResponseWithAssetsAsync(_assetService);
        return Result<HotelResponse>.Success(response);
    }

    /// <inheritdoc />
    public async Task<Result<HotelResponse>> GetHotelAsync(Guid hotelId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;

        _logger.LogInformation("Getting hotel: {HotelId} for tenant: {TenantId}", hotelId, tenantId);

        var hotel = await _readContext.Hotels
            .FirstOrDefaultAsync(h => h.Id == hotelId && h.TenantId == tenantId, cancellationToken);

        if (hotel == null)
        {
            _logger.LogWarning("Hotel not found: {HotelId}", hotelId);
            return Result<HotelResponse>.NotFound("Hotel not found");
        }

        var response = await hotel.ToResponseWithAssetsAsync(_assetService);
        return Result<HotelResponse>.Success(response);
    }

    /// <inheritdoc />
    public async Task<Result<IEnumerable<HotelResponse>>> GetHotelsAsync(int page = 1, int pageSize = 10, string? search = null, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;

        // Validate pagination parameters
        if (page < 1)
        {
            return Result<IEnumerable<HotelResponse>>.BadRequest("Page number must be greater than 0");
        }

        if (pageSize < 1)
        {
            return Result<IEnumerable<HotelResponse>>.BadRequest("Page size must be greater than 0");
        }

        if (pageSize > 100)
        {
            return Result<IEnumerable<HotelResponse>>.BadRequest("Page size cannot exceed 100");
        }

        _logger.LogInformation("Getting hotels for tenant: {TenantId} - Page: {Page}, PageSize: {PageSize}, Search: {Search}", tenantId, page, pageSize, search);

        var query = _readContext.Hotels.AsQueryable();

        // Apply search filter if provided
        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = search.Trim().ToLowerInvariant();
            query = query.Where(h =>
                h.Name.ToLower().Contains(searchTerm) ||
                h.Code.ToLower().Contains(searchTerm) ||
                h.City.ToLower().Contains(searchTerm) ||
                (h.Description != null && h.Description.ToLower().Contains(searchTerm)));
        }

        var hotels = await query
            .OrderBy(h => h.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var response = hotels.ToResponseListWithAssetsAsync(_assetService);
        return Result<IEnumerable<HotelResponse>>.Success(response);
    }

    /// <inheritdoc />
    public async Task<Result<HotelResponse>> UpdateHotelAsync(Guid hotelId, UpdateHotelRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        _logger.LogInformation("Updating hotel: {HotelId} for tenant: {TenantId}", hotelId, tenantId);

        var hotel = await _writeContext.Hotels
            .FirstOrDefaultAsync(h => h.Id == hotelId && h.TenantId == tenantId, cancellationToken);

        if (hotel == null)
        {
            _logger.LogWarning("Hotel not found for update: {HotelId}", hotelId);
            return Result<HotelResponse>.NotFound("Hotel not found");
        }

        // Check for duplicate code if code is being updated
        if (!string.IsNullOrEmpty(request.Code) && request.Code != hotel.Code)
        {
            var existingHotel = await _readContext.Hotels
                .FirstOrDefaultAsync(h => h.TenantId == tenantId && h.Code == request.Code.ToUpperInvariant() && h.Id != hotelId, cancellationToken);

            if (existingHotel != null)
            {
                _logger.LogWarning("Hotel code already exists: {Code} for tenant: {TenantId}", request.Code, tenantId);
                return Result<HotelResponse>.Conflict($"A hotel with code '{request.Code}' already exists in your hotel group(Tenant).");
            }
        }

        hotel.UpdateFromRequest(request, userId);
        await _writeContext.SaveChangesAsync(cancellationToken);

        // Promote any new temporary assets to permanent storage
        await PromoteHotelAssetsAsync(hotel, cancellationToken);

        _logger.LogInformation("Successfully updated hotel: {HotelId}", hotelId);

        var response = await hotel.ToResponseWithAssetsAsync(_assetService);
        return Result<HotelResponse>.Success(response);
    }

    /// <inheritdoc />
    public async Task<Result<HotelResponse>> ActivateHotelAsync(Guid hotelId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        _logger.LogInformation("Activating hotel: {HotelId} for tenant: {TenantId}", hotelId, tenantId);

        var hotel = await _writeContext.Hotels
            .FirstOrDefaultAsync(h => h.Id == hotelId && h.TenantId == tenantId, cancellationToken);

        if (hotel == null)
        {
            _logger.LogWarning("Hotel not found for activation: {HotelId}", hotelId);
            return Result<HotelResponse>.NotFound("Hotel not found");
        }

        hotel.Status = HotelStatus.Active;
        hotel.IsActive = true;
        hotel.ActivatedAt = DateTime.UtcNow;
        hotel.UpdatedAt = DateTime.UtcNow;
        hotel.UpdatedBy = userId;

        await _writeContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully activated hotel: {HotelId}", hotelId);

        var response = await hotel.ToResponseWithAssetsAsync(_assetService);
        return Result<HotelResponse>.Success(response);
    }

    /// <inheritdoc />
    public async Task<Result<HotelResponse>> DeactivateHotelAsync(Guid hotelId, string reason, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        _logger.LogInformation("Deactivating hotel: {HotelId} for tenant: {TenantId}, Reason: {Reason}", hotelId, tenantId, reason);

        var hotel = await _writeContext.Hotels
            .FirstOrDefaultAsync(h => h.Id == hotelId && h.TenantId == tenantId, cancellationToken);

        if (hotel == null)
        {
            _logger.LogWarning("Hotel not found for deactivation: {HotelId}", hotelId);
            return Result<HotelResponse>.NotFound("Hotel not found");
        }

        hotel.Status = HotelStatus.Draft;
        hotel.IsActive = false;
        hotel.UpdatedAt = DateTime.UtcNow;
        hotel.UpdatedBy = userId;

        await _writeContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully deactivated hotel: {HotelId}", hotelId);

        var response = await hotel.ToResponseWithAssetsAsync(_assetService);
        return Result<HotelResponse>.Success(response);
    }

    /// <inheritdoc />
    public async Task<Result> DeleteHotelAsync(Guid hotelId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;
        var userId = _currentUserContext.UserId;

        _logger.LogInformation("Deleting hotel: {HotelId} for tenant: {TenantId}", hotelId, tenantId);

        var hotel = await _writeContext.Hotels
            .FirstOrDefaultAsync(h => h.Id == hotelId && h.TenantId == tenantId, cancellationToken);

        if (hotel == null)
        {
            _logger.LogWarning("Hotel not found for deletion: {HotelId}", hotelId);
            return Result.NotFound("Hotel not found");
        }

        // Check if hotel has active rooms
        var hasRooms = await _readContext.Rooms
            .AnyAsync(r => r.HotelId == hotelId && r.TenantId == tenantId, cancellationToken);

        if (hasRooms)
        {
            _logger.LogWarning("Cannot delete hotel with active rooms: {HotelId}", hotelId);
            return Result.Conflict("Cannot delete hotel that has rooms. Please remove all rooms first.");
        }

        // Check if hotel has active reservations or other dependencies
        // In a real implementation, you would check for:
        // - Active reservations
        // - Rooms with guests
        // - Pending transactions
        // For now, we'll just do a soft delete

        hotel.SoftDelete(userId);
        hotel.IsActive = false;
        hotel.Status = HotelStatus.Draft;

        await _writeContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully deleted hotel: {HotelId}", hotelId);

        return Result.NoContent();
    }

    /// <inheritdoc />
    public async Task<Result<HotelStatsResponse>> GetHotelStatsAsync(Guid hotelId, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;

        _logger.LogInformation("Getting hotel stats: {HotelId} for tenant: {TenantId}", hotelId, tenantId);

        var hotel = await _readContext.Hotels
            .FirstOrDefaultAsync(h => h.Id == hotelId && h.TenantId == tenantId, cancellationToken);

        if (hotel == null)
        {
            _logger.LogWarning("Hotel not found for stats: {HotelId}", hotelId);
            return Result<HotelStatsResponse>.NotFound("Hotel not found");
        }

        // In a real implementation, this would calculate actual statistics from rooms, reservations, and billing data
        var response = hotel.ToStatsResponse();
        return Result<HotelStatsResponse>.Success(response);
    }

    /// <summary>
    /// Promotes temporary assets to permanent storage for a hotel
    /// Also cleans up any old assets that were replaced
    /// </summary>
    private async Task PromoteHotelAssetsAsync(Domain.Hotels.Entities.Hotel hotel, CancellationToken cancellationToken = default)
    {
        // Get current assets from database to detect what needs cleanup
        var existingHotel = await _readContext.Hotels
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Id == hotel.Id, cancellationToken);

        var oldLogoAssetId = existingHotel?.LogoAssetId;
        var oldBackgroundAssetId = existingHotel?.BackgroundAssetId;

        var assetsToPromote = new List<Guid>();
        var assetsToCleanup = new List<Guid>();

        // Collect assets to promote
        if (hotel.LogoAssetId.HasValue)
            assetsToPromote.Add(hotel.LogoAssetId.Value);

        if (hotel.BackgroundAssetId.HasValue)
            assetsToPromote.Add(hotel.BackgroundAssetId.Value);

        // Collect old assets to cleanup (only if they're different from new ones)
        if (oldLogoAssetId.HasValue &&
            oldLogoAssetId != hotel.LogoAssetId &&
            hotel.LogoAssetId.HasValue)
        {
            assetsToCleanup.Add(oldLogoAssetId.Value);
        }

        if (oldBackgroundAssetId.HasValue &&
            oldBackgroundAssetId != hotel.BackgroundAssetId &&
            hotel.BackgroundAssetId.HasValue)
        {
            assetsToCleanup.Add(oldBackgroundAssetId.Value);
        }

        // Promote new temporary assets
        foreach (var assetId in assetsToPromote)
        {
            try
            {
                var promotionResult = await _assetService.PromoteAssetAsync(assetId, hotel.Id, cancellationToken);
                if (!promotionResult.IsSuccess)
                {
                    _logger.LogWarning("Failed to promote asset {AssetId} for hotel {HotelId}: {Error}",
                        assetId, hotel.Id, promotionResult.Error);
                }
                else
                {
                    _logger.LogInformation("Successfully promoted asset {AssetId} for hotel {HotelId}",
                        assetId, hotel.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error promoting asset {AssetId} for hotel {HotelId}", assetId, hotel.Id);
            }
        }

        // Clean up old assets after successful promotions
        foreach (var assetId in assetsToCleanup)
        {
            try
            {
                var deleteResult = await _assetService.DeleteAssetAsync(assetId, cancellationToken);
                if (!deleteResult.IsSuccess)
                {
                    _logger.LogWarning("Failed to delete old asset {AssetId} for hotel {HotelId}: {Error}",
                        assetId, hotel.Id, deleteResult.Error);
                }
                else
                {
                    _logger.LogInformation("Successfully deleted old asset {AssetId} for hotel {HotelId}",
                        assetId, hotel.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting old asset {AssetId} for hotel {HotelId}", assetId, hotel.Id);
                // Continue with other asset deletions even if one fails
            }
        }
    }
}
