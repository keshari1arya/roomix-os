using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Common;
using RoomixOS.Application.Restaurant.Abstractions;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Mappers;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Domain.Restaurant.Enums;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Restaurant.Services;

/// <summary>
/// Service implementation for managing restaurants within hotels
/// </summary>
public class RestaurantManagementService : IRestaurantManagementService
{
    private readonly IRestaurantReadDbContext _readDb;
    private readonly IRestaurantWriteDbContext _writeDb;
    private readonly ICurrentUserContext _currentUser;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IAssetService _assetService;
    private readonly ILogger<RestaurantManagementService> _logger;

    public RestaurantManagementService(
        IRestaurantReadDbContext readDb,
        IRestaurantWriteDbContext writeDb,
        ICurrentUserContext currentUser,
        ISubscriptionService subscriptionService,
        IAssetService assetService,
        ILogger<RestaurantManagementService> logger)
    {
        _readDb = readDb;
        _writeDb = writeDb;
        _currentUser = currentUser;
        _subscriptionService = subscriptionService;
        _assetService = assetService;
        _logger = logger;
    }

    /// <summary>
    /// Ensures the current tenant has restaurant services feature
    /// </summary>
    private async Task<Result<bool>> EnsureRestaurantFeatureAsync(CancellationToken ct)
    {
        var hasFeature = await _subscriptionService.HasFeatureAsync(_currentUser.TenantId, FeatureType.RestaurantServices, ct);
        if (!hasFeature.IsSuccess || hasFeature.Value != true)
        {
            return Result<bool>.Forbidden("Restaurant services not available in your subscription plan");
        }
        return Result<bool>.Success(true);
    }

    public async Task<Result<IEnumerable<RestaurantResponse>>> GetRestaurantsAsync(Guid hotelId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureRestaurantFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<IEnumerable<RestaurantResponse>>.Forbidden(feature.Error ?? "Forbidden");

        var restaurants = await _readDb.Restaurants
            .Where(r => r.TenantId == _currentUser.TenantId && r.HotelId == hotelId && r.DeletedAt == null)
            .Include(r => r.Menus.Where(m => m.IsActive && m.DeletedAt == null))
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.Name)
            .ToListAsync(cancellationToken);

        var responses = new List<RestaurantResponse>();
        foreach (var restaurant in restaurants)
        {
            var response = await restaurant.ToResponseWithAssetsAsync(_assetService);
            responses.Add(response);
        }
        return Result<IEnumerable<RestaurantResponse>>.Success(responses);
    }

    public async Task<Result<RestaurantResponse>> GetRestaurantAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureRestaurantFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<RestaurantResponse>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await _readDb.Restaurants
            .Include(r => r.Menus.Where(m => m.IsActive && m.DeletedAt == null))
            .FirstOrDefaultAsync(r => r.Id == restaurantId && r.TenantId == _currentUser.TenantId && r.HotelId == hotelId && r.DeletedAt == null, cancellationToken);

        if (restaurant == null)
            return Result<RestaurantResponse>.NotFound("Restaurant not found");

        var response = await restaurant.ToResponseWithAssetsAsync(_assetService);
        return Result<RestaurantResponse>.Success(response);
    }

    public async Task<Result<RestaurantResponse>> CreateRestaurantAsync(Guid hotelId, CreateRestaurantRequest request, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureRestaurantFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<RestaurantResponse>.Forbidden(feature.Error ?? "Forbidden");

        // Check if restaurant code already exists for this hotel
        var codeExists = await _readDb.Restaurants
            .AnyAsync(r => r.TenantId == _currentUser.TenantId && r.HotelId == hotelId && r.Code == request.Code && r.DeletedAt == null, cancellationToken);

        if (codeExists)
            return Result<RestaurantResponse>.Conflict($"Restaurant with code '{request.Code}' already exists in this hotel");

        // Check if restaurant name already exists for this hotel
        var nameExists = await _readDb.Restaurants
            .AnyAsync(r => r.TenantId == _currentUser.TenantId && r.HotelId == hotelId && r.Name == request.Name && r.DeletedAt == null, cancellationToken);

        if (nameExists)
            return Result<RestaurantResponse>.Conflict($"Restaurant with name '{request.Name}' already exists in this hotel");

        var entity = request.ToEntity(hotelId);
        entity.TenantId = _currentUser.TenantId;
        entity.CreatedBy = _currentUser.UserId;

        await _writeDb.Restaurants.AddAsync(entity, cancellationToken);
        await _writeDb.SaveChangesAsync(cancellationToken);
        
        await PromoteRestaurantAssetsAsync(entity, cancellationToken);
        var response = await entity.ToResponseWithAssetsAsync(_assetService);
        return Result<RestaurantResponse>.Success(response);
    }

    public async Task<Result<RestaurantResponse>> UpdateRestaurantAsync(Guid hotelId, Guid restaurantId, UpdateRestaurantRequest request, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureRestaurantFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<RestaurantResponse>.Forbidden(feature.Error ?? "Forbidden");

        var entity = await _writeDb.Restaurants
            .FirstOrDefaultAsync(r => r.Id == restaurantId && r.TenantId == _currentUser.TenantId && r.HotelId == hotelId && r.DeletedAt == null, cancellationToken);

        if (entity == null)
            return Result<RestaurantResponse>.NotFound("Restaurant not found");

        // Check if restaurant code conflicts with another restaurant (excluding current)
        var codeConflict = await _readDb.Restaurants
            .AnyAsync(r => r.Id != restaurantId && r.TenantId == _currentUser.TenantId && r.HotelId == hotelId && r.Code == request.Code && r.DeletedAt == null, cancellationToken);

        if (codeConflict)
            return Result<RestaurantResponse>.Conflict($"Another restaurant with code '{request.Code}' already exists in this hotel");

        // Check if restaurant name conflicts with another restaurant (excluding current)
        var nameConflict = await _readDb.Restaurants
            .AnyAsync(r => r.Id != restaurantId && r.TenantId == _currentUser.TenantId && r.HotelId == hotelId && r.Name == request.Name && r.DeletedAt == null, cancellationToken);

        if (nameConflict)
            return Result<RestaurantResponse>.Conflict($"Another restaurant with name '{request.Name}' already exists in this hotel");

        request.Apply(entity);
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = _currentUser.UserId;

        await _writeDb.SaveChangesAsync(cancellationToken);
        
        await PromoteRestaurantAssetsAsync(entity, cancellationToken);
        var response = await entity.ToResponseWithAssetsAsync(_assetService);
        return Result<RestaurantResponse>.Success(response);
    }

    public async Task<Result> SetRestaurantActiveStatusAsync(Guid hotelId, Guid restaurantId, bool isActive, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureRestaurantFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result.Forbidden(feature.Error ?? "Forbidden");

        var entity = await _writeDb.Restaurants
            .FirstOrDefaultAsync(r => r.Id == restaurantId && r.TenantId == _currentUser.TenantId && r.HotelId == hotelId && r.DeletedAt == null, cancellationToken);

        if (entity == null)
            return Result.NotFound("Restaurant not found");

        entity.IsActive = isActive;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = _currentUser.UserId;

        await _writeDb.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteRestaurantAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureRestaurantFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result.Forbidden(feature.Error ?? "Forbidden");

        var entity = await _writeDb.Restaurants
            .Include(r => r.Menus)
            .Include(r => r.Orders)
            .FirstOrDefaultAsync(r => r.Id == restaurantId && r.TenantId == _currentUser.TenantId && r.HotelId == hotelId && r.DeletedAt == null, cancellationToken);

        if (entity == null)
            return Result.NotFound("Restaurant not found");

        // Check if restaurant has active orders
        var hasActiveOrders = entity.Orders?.Any(o => o.Status != OrderStatus.Delivered && o.Status != OrderStatus.Cancelled && o.Status != OrderStatus.Rejected) ?? false;
        if (hasActiveOrders)
            return Result.BadRequest("Cannot delete restaurant with active orders");

        // Soft delete the restaurant
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = _currentUser.UserId;

        await _writeDb.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<IEnumerable<RestaurantResponse>>> GetOpenRestaurantsAsync(Guid hotelId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureRestaurantFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<IEnumerable<RestaurantResponse>>.Forbidden(feature.Error ?? "Forbidden");

        var restaurants = await _readDb.Restaurants
            .Where(r => r.TenantId == _currentUser.TenantId && r.HotelId == hotelId && r.IsActive && r.DeletedAt == null)
            .Include(r => r.Menus.Where(m => m.IsActive && m.DeletedAt == null))
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.Name)
            .ToListAsync(cancellationToken);

        // Filter restaurants that are currently open
        var openRestaurants = restaurants.Where(r => r.IsOpenNow()).ToList();
        var responses = new List<RestaurantResponse>();
        foreach (var restaurant in openRestaurants)
        {
            var response = await restaurant.ToResponseWithAssetsAsync(_assetService);
            responses.Add(response);
        }

        return Result<IEnumerable<RestaurantResponse>>.Success(responses);
    }

    public async Task<Result<IEnumerable<RestaurantResponse>>> GetRestaurantsByCuisineAsync(Guid hotelId, CuisineType cuisineType, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureRestaurantFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<IEnumerable<RestaurantResponse>>.Forbidden(feature.Error ?? "Forbidden");

        var restaurants = await _readDb.Restaurants
            .Where(r => r.TenantId == _currentUser.TenantId && r.HotelId == hotelId && r.CuisineType == cuisineType && r.IsActive && r.DeletedAt == null)
            .Include(r => r.Menus.Where(m => m.IsActive && m.DeletedAt == null))
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.Name)
            .ToListAsync(cancellationToken);

        var responses = new List<RestaurantResponse>();
        foreach (var restaurant in restaurants)
        {
            var response = await restaurant.ToResponseWithAssetsAsync(_assetService);
            responses.Add(response);
        }
        return Result<IEnumerable<RestaurantResponse>>.Success(responses);
    }

    public async Task<Result<IEnumerable<GuestRestaurantResponse>>> GetActiveRestaurantsForGuestAsync(Guid hotelId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureRestaurantFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<IEnumerable<GuestRestaurantResponse>>.Forbidden(feature.Error ?? "Forbidden");

        var restaurants = await _readDb.Restaurants
            .Where(r => r.TenantId == _currentUser.TenantId && r.HotelId == hotelId && r.IsActive && r.DeletedAt == null)
            .OrderBy(r => r.DisplayOrder)
            .ToListAsync(cancellationToken);

        var guestRestaurants = new List<GuestRestaurantResponse>();
        foreach (var restaurant in restaurants)
        {
            string? imageUrl = null;
            string? logoUrl = null;

            if (restaurant.ImageAssetId.HasValue)
            {
                var imageUrlResult = await _assetService.GetAssetDownloadUrlAsync(restaurant.ImageAssetId.Value, 240);
                if (imageUrlResult.IsSuccess)
                {
                    imageUrl = imageUrlResult.Value;
                }
            }

            if (restaurant.LogoAssetId.HasValue)
            {
                var logoUrlResult = await _assetService.GetAssetDownloadUrlAsync(restaurant.LogoAssetId.Value, 240);
                if (logoUrlResult.IsSuccess)
                {
                    logoUrl = logoUrlResult.Value;
                }
            }

            guestRestaurants.Add(new GuestRestaurantResponse
            {
                RestaurantId = restaurant.Id,
                Name = restaurant.Name,
                Description = restaurant.Description,
                Code = restaurant.Code,
                Type = restaurant.Type,
                CuisineType = restaurant.CuisineType,
                Location = restaurant.Location,
                ContactPhone = restaurant.ContactPhone,
                ContactEmail = restaurant.ContactEmail,
                ImageUrl = imageUrl,
                LogoUrl = logoUrl,
                DisplayOrder = restaurant.DisplayOrder,
                AcceptsReservations = restaurant.AcceptsReservations,
                AllowsRoomService = restaurant.AllowsRoomService,
                MenuCount = restaurant.Menus?.Count(m => m.IsActive && m.DeletedAt == null) ?? 0,
                IsOpenNow = IsRestaurantOpen(restaurant.OpeningTime, restaurant.ClosingTime),
                OpeningTime = restaurant.OpeningTime?.ToString(@"hh\:mm"),
                ClosingTime = restaurant.ClosingTime?.ToString(@"hh\:mm"),
                SeatingCapacity = restaurant.SeatingCapacity,
                TypeLabel = GetRestaurantTypeLabel(restaurant.Type),
                CuisineLabel = GetCuisineTypeLabel(restaurant.CuisineType),
                StatusMessage = GetStatusMessage(restaurant.OpeningTime, restaurant.ClosingTime)
            });
        }

        return Result<IEnumerable<GuestRestaurantResponse>>.Success(guestRestaurants);
    }

    public async Task<Result<GuestRestaurantResponse>> GetRestaurantForGuestAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureRestaurantFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<GuestRestaurantResponse>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await _readDb.Restaurants
            .FirstOrDefaultAsync(r => r.Id == restaurantId && r.TenantId == _currentUser.TenantId && r.HotelId == hotelId && r.IsActive && r.DeletedAt == null, cancellationToken);
        
        if (restaurant == null) return Result<GuestRestaurantResponse>.NotFound("Restaurant not found or inactive");

        string? imageUrl = null;
        string? logoUrl = null;

        if (restaurant.ImageAssetId.HasValue)
        {
            var imageUrlResult = await _assetService.GetAssetDownloadUrlAsync(restaurant.ImageAssetId.Value, 240, cancellationToken);
            if (imageUrlResult.IsSuccess)
            {
                imageUrl = imageUrlResult.Value;
            }
        }

        if (restaurant.LogoAssetId.HasValue)
        {
            var logoUrlResult = await _assetService.GetAssetDownloadUrlAsync(restaurant.LogoAssetId.Value, 240, cancellationToken);
            if (logoUrlResult.IsSuccess)
            {
                logoUrl = logoUrlResult.Value;
            }
        }

        var guestResponse = new GuestRestaurantResponse
        {
            RestaurantId = restaurant.Id,
            Name = restaurant.Name,
            Description = restaurant.Description,
            Code = restaurant.Code,
            Type = restaurant.Type,
            CuisineType = restaurant.CuisineType,
            Location = restaurant.Location,
            ContactPhone = restaurant.ContactPhone,
            ContactEmail = restaurant.ContactEmail,
            ImageUrl = imageUrl,
            LogoUrl = logoUrl,
            DisplayOrder = restaurant.DisplayOrder,
            AcceptsReservations = restaurant.AcceptsReservations,
            AllowsRoomService = restaurant.AllowsRoomService,
            MenuCount = await _readDb.Menus.CountAsync(m => m.RestaurantId == restaurantId && m.IsActive && m.DeletedAt == null, cancellationToken),
            IsOpenNow = IsRestaurantOpen(restaurant.OpeningTime, restaurant.ClosingTime),
            OpeningTime = restaurant.OpeningTime?.ToString(@"hh\:mm"),
            ClosingTime = restaurant.ClosingTime?.ToString(@"hh\:mm"),
            SeatingCapacity = restaurant.SeatingCapacity,
            TypeLabel = GetRestaurantTypeLabel(restaurant.Type),
            CuisineLabel = GetCuisineTypeLabel(restaurant.CuisineType),
            StatusMessage = GetStatusMessage(restaurant.OpeningTime, restaurant.ClosingTime)
        };

        return Result<GuestRestaurantResponse>.Success(guestResponse);
    }

    private static bool IsRestaurantOpen(TimeOnly? openingTime, TimeOnly? closingTime)
    {
        if (!openingTime.HasValue || !closingTime.HasValue) return true; // Open 24/7 if no hours set
        
        var currentTime = TimeOnly.FromDateTime(DateTime.Now);
        return currentTime >= openingTime && currentTime <= closingTime;
    }

    private static string GetRestaurantTypeLabel(RestaurantType type)
    {
        return type switch
        {
            RestaurantType.MainDining => "Main Dining",
            RestaurantType.Specialty => "Specialty Restaurant",
            RestaurantType.RoomService => "Room Service",
            RestaurantType.BarAndLounge => "Bar & Lounge",
            RestaurantType.Cafe => "Café",
            RestaurantType.Buffet => "Buffet",
            _ => "Restaurant"
        };
    }

    private static string GetCuisineTypeLabel(CuisineType type)
    {
        return type switch
        {
            CuisineType.International => "International",
            CuisineType.Chinese => "Chinese",
            CuisineType.Continental => "Continental",
            CuisineType.Indian => "Indian",
            CuisineType.Italian => "Italian",
            CuisineType.Japanese => "Japanese",
            CuisineType.Mexican => "Mexican",
            CuisineType.Mediterranean => "Mediterranean",
            CuisineType.Thai => "Thai",
            CuisineType.French => "French",
            CuisineType.American => "American",
            _ => "Mixed"
        };
    }

    private static string GetStatusMessage(TimeOnly? openingTime, TimeOnly? closingTime)
    {
        if (!openingTime.HasValue || !closingTime.HasValue) return "Open 24 hours";
        
        var isOpen = IsRestaurantOpen(openingTime, closingTime);
        return isOpen ? "Open now" : $"Opens at {openingTime.Value:HH:mm}";
    }

    private async Task PromoteRestaurantAssetsAsync(Domain.Restaurant.Entities.Restaurant restaurant, CancellationToken cancellationToken = default)
    {
        // Get current assets from database to detect what needs cleanup
        var existingRestaurant = await _readDb.Restaurants
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == restaurant.Id, cancellationToken);

        var oldImageAssetId = existingRestaurant?.ImageAssetId;
        var oldLogoAssetId = existingRestaurant?.LogoAssetId;

        var assetsToPromote = new List<Guid>();
        var assetsToCleanup = new List<Guid>();

        // Collect assets to promote
        if (restaurant.ImageAssetId.HasValue)
            assetsToPromote.Add(restaurant.ImageAssetId.Value);

        if (restaurant.LogoAssetId.HasValue)
            assetsToPromote.Add(restaurant.LogoAssetId.Value);

        // Collect old assets to cleanup (only if they're different from new ones)
        if (oldImageAssetId.HasValue &&
            oldImageAssetId != restaurant.ImageAssetId &&
            restaurant.ImageAssetId.HasValue)
        {
            assetsToCleanup.Add(oldImageAssetId.Value);
        }

        if (oldLogoAssetId.HasValue &&
            oldLogoAssetId != restaurant.LogoAssetId &&
            restaurant.LogoAssetId.HasValue)
        {
            assetsToCleanup.Add(oldLogoAssetId.Value);
        }

        // Promote new temporary assets
        foreach (var assetId in assetsToPromote)
        {
            try
            {
                var promotionResult = await _assetService.PromoteAssetAsync(assetId, restaurant.Id, cancellationToken);
                if (!promotionResult.IsSuccess)
                {
                    _logger.LogWarning("Failed to promote asset {AssetId} for restaurant {RestaurantId}: {Error}",
                        assetId, restaurant.Id, promotionResult.Error);
                }
                else
                {
                    _logger.LogInformation("Successfully promoted asset {AssetId} for restaurant {RestaurantId}",
                        assetId, restaurant.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error promoting asset {AssetId} for restaurant {RestaurantId}", assetId, restaurant.Id);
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
                    _logger.LogWarning("Failed to delete old asset {AssetId} for restaurant {RestaurantId}: {Error}",
                        assetId, restaurant.Id, deleteResult.Error);
                }
                else
                {
                    _logger.LogInformation("Successfully deleted old asset {AssetId} for restaurant {RestaurantId}",
                        assetId, restaurant.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting old asset {AssetId} for restaurant {RestaurantId}", assetId, restaurant.Id);
                // Continue with other asset deletions even if one fails
            }
        }
    }
}
