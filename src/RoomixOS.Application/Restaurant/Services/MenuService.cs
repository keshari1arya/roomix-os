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
using RoomixOS.Domain.Restaurant.Entities;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Restaurant.Services;

public class MenuService : IMenuService
{
    private readonly IRestaurantReadDbContext _readDb;
    private readonly IRestaurantWriteDbContext _writeDb;
    private readonly ICurrentUserContext _currentUser;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IAssetService _assetService;
    private readonly ILogger<MenuService> _logger;

    public MenuService(IRestaurantReadDbContext readDb,
        IRestaurantWriteDbContext writeDb,
        ICurrentUserContext currentUser,
        ISubscriptionService subscriptionService,
        IAssetService assetService,
        ILogger<MenuService> logger)
    {
        _readDb = readDb;
        _writeDb = writeDb;
        _currentUser = currentUser;
        _subscriptionService = subscriptionService;
        _assetService = assetService;
        _logger = logger;
    }

    private async Task<Result<bool>> EnsureFeatureAsync(CancellationToken ct)
    {
        var has = await _subscriptionService.HasFeatureAsync(_currentUser.TenantId, FeatureType.RestaurantServices, ct);
        if (!has.IsSuccess || has.Value != true) return Result<bool>.Forbidden("Restaurant services not available");
        return Result<bool>.Success(true);
    }

    private async Task<Result<bool>> ValidateRestaurantAsync(Guid hotelId, Guid restaurantId, CancellationToken ct)
    {
        var restaurantExists = await _readDb.Restaurants
            .AnyAsync(r => r.Id == restaurantId && r.HotelId == hotelId && r.TenantId == _currentUser.TenantId && r.DeletedAt == null, ct);
        if (!restaurantExists) return Result<bool>.NotFound("Restaurant not found");
        return Result<bool>.Success(true);
    }

    public async Task<Result<IEnumerable<MenuResponse>>> GetMenusAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<IEnumerable<MenuResponse>>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<IEnumerable<MenuResponse>>.NotFound(restaurant.Error ?? "Restaurant not found");

        var menus = await _readDb.Menus
            .Where(m => m.TenantId == _currentUser.TenantId && m.HotelId == hotelId && m.RestaurantId == restaurantId && m.DeletedAt == null)
            .OrderBy(m => m.DisplayOrder)
            .Select(m => new MenuResponse
            {
                Id = m.Id,
                HotelId = m.HotelId,
                Name = m.Name,
                Description = m.Description,
                Type = m.Type,
                IsActive = m.IsActive,
                DisplayOrder = m.DisplayOrder,
                ImageUrl = m.ImageUrl,
                CategoryCount = m.Categories.Count(),
                ItemCount = m.Items.Count()
            })
            .ToListAsync(cancellationToken);

        return Result<IEnumerable<MenuResponse>>.Success(menus);
    }

    public async Task<Result<MenuResponse>> GetMenuAsync(Guid hotelId, Guid restaurantId, Guid menuId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<MenuResponse>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<MenuResponse>.NotFound(restaurant.Error ?? "Restaurant not found");

        var menu = await _readDb.Menus
            .FirstOrDefaultAsync(m => m.Id == menuId && m.TenantId == _currentUser.TenantId && m.HotelId == hotelId && m.RestaurantId == restaurantId && m.DeletedAt == null, cancellationToken);
        if (menu == null) return Result<MenuResponse>.NotFound("Menu not found");
        return Result<MenuResponse>.Success(menu.ToResponse());
    }

    public async Task<Result<MenuResponse>> CreateMenuAsync(Guid hotelId, Guid restaurantId, CreateMenuRequest request, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<MenuResponse>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<MenuResponse>.NotFound(restaurant.Error ?? "Restaurant not found");

        var exists = await _readDb.Menus.AnyAsync(m => m.TenantId == _currentUser.TenantId && m.HotelId == hotelId && m.RestaurantId == restaurantId && m.Name == request.Name && m.DeletedAt == null, cancellationToken);
        if (exists) return Result<MenuResponse>.Conflict("Menu name already exists");

        var entity = request.ToEntity(hotelId, restaurantId);
        entity.TenantId = _currentUser.TenantId;
        await _writeDb.Menus.AddAsync(entity, cancellationToken);
        await _writeDb.SaveChangesAsync(cancellationToken);
        return Result<MenuResponse>.Success(entity.ToResponse());
    }

    public async Task<Result<MenuResponse>> UpdateMenuAsync(Guid hotelId, Guid restaurantId, Guid menuId, UpdateMenuRequest request, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<MenuResponse>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<MenuResponse>.NotFound(restaurant.Error ?? "Restaurant not found");

        var entity = await _writeDb.Menus.FirstOrDefaultAsync(m => m.Id == menuId && m.TenantId == _currentUser.TenantId && m.HotelId == hotelId && m.RestaurantId == restaurantId && m.DeletedAt == null, cancellationToken);
        if (entity == null) return Result<MenuResponse>.NotFound("Menu not found");

        var nameClash = await _readDb.Menus.AnyAsync(m => m.Id != menuId && m.TenantId == _currentUser.TenantId && m.HotelId == hotelId && m.RestaurantId == restaurantId && m.Name == request.Name && m.DeletedAt == null, cancellationToken);
        if (nameClash) return Result<MenuResponse>.Conflict("Menu name already exists");

        request.Apply(entity);
        await _writeDb.SaveChangesAsync(cancellationToken);
        return Result<MenuResponse>.Success(entity.ToResponse());
    }

    public async Task<Result> SetMenuActiveStatusAsync(Guid hotelId, Guid restaurantId, Guid menuId, bool isActive, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result.NotFound(restaurant.Error ?? "Restaurant not found");

        var entity = await _writeDb.Menus.FirstOrDefaultAsync(m => m.Id == menuId && m.TenantId == _currentUser.TenantId && m.HotelId == hotelId && m.RestaurantId == restaurantId && m.DeletedAt == null, cancellationToken);
        if (entity == null) return Result.NotFound("Menu not found");
        entity.IsActive = isActive;
        await _writeDb.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<IEnumerable<MenuCategoryResponse>>> GetCategoriesAsync(Guid hotelId, Guid restaurantId, Guid menuId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<IEnumerable<MenuCategoryResponse>>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<IEnumerable<MenuCategoryResponse>>.NotFound(restaurant.Error ?? "Restaurant not found");

        var list = await _readDb.MenuCategories
            .Where(c => c.TenantId == _currentUser.TenantId && c.HotelId == hotelId && c.RestaurantId == restaurantId && c.MenuId == menuId && c.DeletedAt == null)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync(cancellationToken);
        return Result<IEnumerable<MenuCategoryResponse>>.Success(list.Select(c => c.ToResponse()));
    }

    public async Task<Result<MenuCategoryResponse>> CreateCategoryAsync(Guid hotelId, Guid restaurantId, Guid menuId, CreateMenuCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<MenuCategoryResponse>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<MenuCategoryResponse>.NotFound(restaurant.Error ?? "Restaurant not found");

        var menu = await _readDb.Menus.FirstOrDefaultAsync(m => m.Id == menuId && m.TenantId == _currentUser.TenantId && m.HotelId == hotelId && m.RestaurantId == restaurantId, cancellationToken);
        if (menu == null) return Result<MenuCategoryResponse>.NotFound("Menu not found");

        var entity = request.ToEntity(hotelId, restaurantId, menuId);
        entity.TenantId = _currentUser.TenantId;
        await _writeDb.MenuCategories.AddAsync(entity, cancellationToken);
        await _writeDb.SaveChangesAsync(cancellationToken);
        return Result<MenuCategoryResponse>.Success(entity.ToResponse());
    }

    public async Task<Result<MenuCategoryResponse>> UpdateCategoryAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid categoryId, UpdateMenuCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<MenuCategoryResponse>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<MenuCategoryResponse>.NotFound(restaurant.Error ?? "Restaurant not found");

        var entity = await _writeDb.MenuCategories.FirstOrDefaultAsync(c => c.Id == categoryId && c.MenuId == menuId && c.RestaurantId == restaurantId && c.TenantId == _currentUser.TenantId && c.HotelId == hotelId && c.DeletedAt == null, cancellationToken);
        if (entity == null) return Result<MenuCategoryResponse>.NotFound("Category not found");

        request.Apply(entity);
        await _writeDb.SaveChangesAsync(cancellationToken);
        return Result<MenuCategoryResponse>.Success(entity.ToResponse());
    }

    public async Task<Result> RemoveCategoryAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid categoryId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result.NotFound(restaurant.Error ?? "Restaurant not found");

        var entity = await _writeDb.MenuCategories.FirstOrDefaultAsync(c => c.Id == categoryId && c.MenuId == menuId && c.RestaurantId == restaurantId && c.TenantId == _currentUser.TenantId && c.HotelId == hotelId && c.DeletedAt == null, cancellationToken);
        if (entity == null) return Result.NotFound("Category not found");

        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = _currentUser.UserId;
        await _writeDb.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<IEnumerable<MenuItemResponse>>> GetItemsAsync(Guid hotelId, Guid restaurantId, Guid menuId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<IEnumerable<MenuItemResponse>>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<IEnumerable<MenuItemResponse>>.NotFound(restaurant.Error ?? "Restaurant not found");

        var items = await _readDb.MenuItems
            .Where(i => i.TenantId == _currentUser.TenantId && i.HotelId == hotelId && i.RestaurantId == restaurantId && i.MenuId == menuId && i.DeletedAt == null)
            .OrderBy(i => i.DisplayOrder)
            .ToListAsync(cancellationToken);
        
        // Convert to responses with asset URLs
        var responses = new List<MenuItemResponse>();
        foreach (var item in items)
        {
            var response = await item.ToResponseWithAssetsAsync(_assetService);
            responses.Add(response);
        }
        
        return Result<IEnumerable<MenuItemResponse>>.Success(responses);
    }

    public async Task<Result<MenuItemResponse>> CreateItemAsync(Guid hotelId, Guid restaurantId, Guid menuId, CreateMenuItemRequest request, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<MenuItemResponse>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<MenuItemResponse>.NotFound(restaurant.Error ?? "Restaurant not found");

        var categoryExists = await _readDb.MenuCategories.AnyAsync(c => c.Id == request.MenuCategoryId && c.MenuId == menuId && c.RestaurantId == restaurantId && c.HotelId == hotelId && c.TenantId == _currentUser.TenantId && c.DeletedAt == null, cancellationToken);
        if (!categoryExists) return Result<MenuItemResponse>.BadRequest("Invalid category for this menu");

        var entity = request.ToEntity(hotelId, restaurantId, menuId);
        entity.TenantId = _currentUser.TenantId;
        await _writeDb.MenuItems.AddAsync(entity, cancellationToken);
        await _writeDb.SaveChangesAsync(cancellationToken);

        // Promote temporary assets to permanent storage
        await PromoteMenuItemAssetsAsync(entity, cancellationToken);

        var response = await entity.ToResponseWithAssetsAsync(_assetService);
        return Result<MenuItemResponse>.Success(response);
    }

    public async Task<Result<MenuItemResponse>> UpdateItemAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid itemId, UpdateMenuItemRequest request, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<MenuItemResponse>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<MenuItemResponse>.NotFound(restaurant.Error ?? "Restaurant not found");

        var entity = await _writeDb.MenuItems.FirstOrDefaultAsync(i => i.Id == itemId && i.MenuId == menuId && i.RestaurantId == restaurantId && i.HotelId == hotelId && i.TenantId == _currentUser.TenantId && i.DeletedAt == null, cancellationToken);
        if (entity == null) return Result<MenuItemResponse>.NotFound("Item not found");

        request.Apply(entity);
        await _writeDb.SaveChangesAsync(cancellationToken);

        // Promote temporary assets to permanent storage
        await PromoteMenuItemAssetsAsync(entity, cancellationToken);

        var response = await entity.ToResponseWithAssetsAsync(_assetService);
        return Result<MenuItemResponse>.Success(response);
    }

    public async Task<Result<MenuItemResponse>> SetItemAvailabilityAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid itemId, bool isAvailable, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<MenuItemResponse>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<MenuItemResponse>.NotFound(restaurant.Error ?? "Restaurant not found");

        var entity = await _writeDb.MenuItems.FirstOrDefaultAsync(i => i.Id == itemId && i.RestaurantId == restaurantId && i.HotelId == hotelId && i.MenuId == menuId && i.TenantId == _currentUser.TenantId && i.DeletedAt == null, cancellationToken);
        if (entity == null) return Result<MenuItemResponse>.NotFound("Item not found");

        entity.IsAvailable = isAvailable;
        await _writeDb.SaveChangesAsync(cancellationToken);
        return Result<MenuItemResponse>.Success(entity.ToResponse());
    }

    public async Task<Result> RemoveItemAsync(Guid hotelId, Guid restaurantId, Guid menuId, Guid itemId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result.NotFound(restaurant.Error ?? "Restaurant not found");

        var entity = await _writeDb.MenuItems.FirstOrDefaultAsync(i => i.Id == itemId && i.MenuId == menuId && i.RestaurantId == restaurantId && i.HotelId == hotelId && i.TenantId == _currentUser.TenantId && i.DeletedAt == null, cancellationToken);
        if (entity == null) return Result.NotFound("Item not found");

        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = _currentUser.UserId;
        await _writeDb.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<IEnumerable<GuestMenuResponse>>> GetActiveMenusForGuestAsync(Guid hotelId, Guid restaurantId, CancellationToken cancellationToken = default)
    {
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess) return Result<IEnumerable<GuestMenuResponse>>.Forbidden(feature.Error ?? "Forbidden");

        var restaurant = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurant.IsSuccess) return Result<IEnumerable<GuestMenuResponse>>.NotFound(restaurant.Error ?? "Restaurant not found");

        var menus = await _readDb.Menus
            .Where(m => m.TenantId == _currentUser.TenantId && m.HotelId == hotelId && m.RestaurantId == restaurantId && m.IsActive && m.DeletedAt == null)
            .Include(m => m.Categories.Where(c => c.DeletedAt == null))
            .Include(m => m.Items.Where(i => i.DeletedAt == null && i.IsAvailable))
            .OrderBy(m => m.DisplayOrder)
            .Select(m => new GuestMenuResponse
            {
                MenuId = m.Id,
                MenuName = m.Name,
                Categories = m.Categories
                    .Where(c => c.DeletedAt == null)
                    .OrderBy(c => c.DisplayOrder)
                    .Select(c => new GuestMenuCategoryResponse
                    {
                        Id = c.Id,
                        Name = c.Name,
                        DisplayOrder = c.DisplayOrder
                    }).ToList(),
                Items = m.Items
                    .Where(i => i.DeletedAt == null && i.IsAvailable)
                    .OrderBy(i => i.DisplayOrder)
                    .Select(i => new GuestMenuItemResponse
                    {
                        Id = i.Id,
                        Name = i.Name,
                        Description = i.Description,
                        Price = i.BasePrice,
                        IsAvailable = i.IsAvailable,
                        PreparationTimeMinutes = i.PreparationTimeMinutes
                    }).ToList()
            })
            .ToListAsync(cancellationToken);

        return Result<IEnumerable<GuestMenuResponse>>.Success(menus);
    }

    private async Task PromoteMenuItemAssetsAsync(MenuItem menuItem, CancellationToken cancellationToken = default)
    {
        // Get current assets from database to detect what needs cleanup
        var existingMenuItem = await _readDb.MenuItems
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == menuItem.Id, cancellationToken);

        var oldImageAssetId = existingMenuItem?.ImageAssetId;
        var oldThumbnailAssetId = existingMenuItem?.ThumbnailAssetId;

        var assetsToPromote = new List<Guid>();
        var assetsToCleanup = new List<Guid>();

        // Collect assets to promote
        if (menuItem.ImageAssetId.HasValue)
            assetsToPromote.Add(menuItem.ImageAssetId.Value);

        if (menuItem.ThumbnailAssetId.HasValue)
            assetsToPromote.Add(menuItem.ThumbnailAssetId.Value);

        // Collect old assets to cleanup (only if they're different from new ones)
        if (oldImageAssetId.HasValue &&
            oldImageAssetId != menuItem.ImageAssetId &&
            menuItem.ImageAssetId.HasValue)
        {
            assetsToCleanup.Add(oldImageAssetId.Value);
        }

        if (oldThumbnailAssetId.HasValue &&
            oldThumbnailAssetId != menuItem.ThumbnailAssetId &&
            menuItem.ThumbnailAssetId.HasValue)
        {
            assetsToCleanup.Add(oldThumbnailAssetId.Value);
        }

        // Promote new temporary assets
        foreach (var assetId in assetsToPromote)
        {
            try
            {
                var promotionResult = await _assetService.PromoteAssetAsync(assetId, menuItem.Id, cancellationToken);
                if (!promotionResult.IsSuccess)
                {
                    _logger.LogWarning("Failed to promote asset {AssetId} for menu item {MenuItemId}: {Error}",
                        assetId, menuItem.Id, promotionResult.Error);
                }
                else
                {
                    _logger.LogInformation("Successfully promoted asset {AssetId} for menu item {MenuItemId}",
                        assetId, menuItem.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error promoting asset {AssetId} for menu item {MenuItemId}", assetId, menuItem.Id);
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
                    _logger.LogWarning("Failed to delete old asset {AssetId} for menu item {MenuItemId}: {Error}",
                        assetId, menuItem.Id, deleteResult.Error);
                }
                else
                {
                    _logger.LogInformation("Successfully deleted old asset {AssetId} for menu item {MenuItemId}",
                        assetId, menuItem.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting old asset {AssetId} for menu item {MenuItemId}", assetId, menuItem.Id);
                // Continue with other asset deletions even if one fails
            }
        }
    }
}



