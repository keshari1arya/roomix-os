using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Restaurant.Abstractions;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Mappers;
using RoomixOS.Application.Restaurant.Models;
using RoomixOS.Application.Restaurant.Request;
using RoomixOS.Application.Restaurant.Response;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Domain.Restaurant.Entities;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Restaurant.Services;

public class MenuBulkUploadService : IMenuBulkUploadService
{
    private readonly IRestaurantReadDbContext _readDb;
    private readonly IRestaurantWriteDbContext _writeDb;
    private readonly ICurrentUserContext _currentUser;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IMenuExcelParserService _parserService;
    private readonly IMenuBulkUploadValidatorService _validatorService;

    public MenuBulkUploadService(
        IRestaurantReadDbContext readDb,
        IRestaurantWriteDbContext writeDb,
        ICurrentUserContext currentUser,
        ISubscriptionService subscriptionService,
        IMenuExcelParserService parserService,
        IMenuBulkUploadValidatorService validatorService)
    {
        _readDb = readDb;
        _writeDb = writeDb;
        _currentUser = currentUser;
        _subscriptionService = subscriptionService;
        _parserService = parserService;
        _validatorService = validatorService;
    }

    public async Task<Result<BulkMenuUploadResponse>> ProcessBulkUploadAsync(
        Guid hotelId,
        Guid restaurantId,
        BulkMenuUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        // Validate feature access
        var feature = await EnsureFeatureAsync(cancellationToken);
        if (!feature.IsSuccess)
            return Result<BulkMenuUploadResponse>.Forbidden(feature.Error ?? "Forbidden");

        // Validate restaurant exists
        var restaurantCheck = await ValidateRestaurantAsync(hotelId, restaurantId, cancellationToken);
        if (!restaurantCheck.IsSuccess)
            return Result<BulkMenuUploadResponse>.NotFound(restaurantCheck.Error ?? "Restaurant not found");

        var response = new BulkMenuUploadResponse();

        using var stream = request.File.OpenReadStream();
        var (data, parseErrors) = _parserService.ParseExcelFile(stream);

        if (parseErrors.Any())
        {
            response.Success = false;
            response.Message = "Failed to parse Excel file";
            response.Errors.AddRange(parseErrors);
            response.Statistics.TotalErrors = parseErrors.Count;
            return Result<BulkMenuUploadResponse>.Success(response);
        }

        var (validationErrors, warnings) = _validatorService.ValidateData(data);
        response.Errors.AddRange(validationErrors);
        response.Warnings.AddRange(warnings);
        response.Statistics.TotalErrors = validationErrors.Count;
        response.Statistics.TotalWarnings = warnings.Count;

        if (validationErrors.Any())
        {
            response.Success = false;
            response.Message = $"Validation failed with {validationErrors.Count} error(s)";
            return Result<BulkMenuUploadResponse>.Success(response);
        }

        if (request.ValidateOnly)
        {
            response.Success = true;
            response.Message = "Validation successful. No data was imported.";
            return Result<BulkMenuUploadResponse>.Success(response);
        }

        await ProcessDataAsync(hotelId, restaurantId, data, request.Mode, response, cancellationToken);

        if (response.Statistics.TotalErrors > 0)
        {
            response.Success = false;
            response.Message = $"Upload completed with {response.Statistics.TotalErrors} error(s)";
        }
        else
        {
            response.Success = true;
            response.Message = $"Successfully uploaded {response.Statistics.MenusCreated + response.Statistics.MenusUpdated} menu(s), " +
                               $"{response.Statistics.CategoriesCreated + response.Statistics.CategoriesUpdated} category(ies), " +
                               $"{response.Statistics.ItemsCreated + response.Statistics.ItemsUpdated} item(s)";
        }

        return Result<BulkMenuUploadResponse>.Success(response);
    }

    private async Task ProcessDataAsync(
        Guid hotelId,
        Guid restaurantId,
        BulkMenuData data,
        BulkUploadMode mode,
        BulkMenuUploadResponse response,
        CancellationToken cancellationToken)
    {
        if (mode == BulkUploadMode.Replace)
        {
            var existingMenus = await _writeDb.Menus
                .Where(m => m.TenantId == _currentUser.TenantId &&
                            m.HotelId == hotelId &&
                            m.RestaurantId == restaurantId &&
                            m.DeletedAt == null)
                .ToListAsync(cancellationToken);

            foreach (var menu in existingMenus)
            {
                menu.DeletedAt = DateTime.UtcNow;
                menu.DeletedBy = _currentUser.UserId;
            }

            await _writeDb.SaveChangesAsync(cancellationToken);
        }

        var menuMapping = await ProcessMenusAsync(hotelId, restaurantId, data.Menus, mode, response, cancellationToken);
        var categoryMapping = await ProcessCategoriesAsync(hotelId, restaurantId, data.Categories, menuMapping, mode, response, cancellationToken);
        await ProcessItemsAsync(hotelId, restaurantId, data.Items, menuMapping, categoryMapping, mode, response, cancellationToken);

        await _writeDb.SaveChangesAsync(cancellationToken);
    }

    private async Task<Dictionary<string, Guid>> ProcessMenusAsync(
        Guid hotelId,
        Guid restaurantId,
        List<MenuData> menus,
        BulkUploadMode mode,
        BulkMenuUploadResponse response,
        CancellationToken cancellationToken)
    {
        var menuMapping = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);

        foreach (var menuData in menus)
        {
            var existing = await _writeDb.Menus
                .FirstOrDefaultAsync(m =>
                    m.TenantId == _currentUser.TenantId &&
                    m.HotelId == hotelId &&
                    m.RestaurantId == restaurantId &&
                    m.Name == menuData.Name &&
                    m.DeletedAt == null,
                    cancellationToken);

            if (existing != null)
            {
                if (mode == BulkUploadMode.Create)
                {
                    response.Statistics.MenusSkipped++;
                    menuMapping[menuData.Name] = existing.Id;
                    continue;
                }

                menuData.ApplyToMenuEntity(existing);
                existing.UpdatedAt = DateTime.UtcNow;
                existing.UpdatedBy = _currentUser.UserId;
                response.Statistics.MenusUpdated++;
                menuMapping[menuData.Name] = existing.Id;
            }
            else
            {
                var menu = menuData.ToNewMenuEntity(_currentUser.TenantId, hotelId, restaurantId);
                _writeDb.Menus.Add(menu);
                await _writeDb.SaveChangesAsync(cancellationToken);

                response.Statistics.MenusCreated++;
                menuMapping[menuData.Name] = menu.Id;
            }
        }

        return menuMapping;
    }

    private async Task<Dictionary<string, Guid>> ProcessCategoriesAsync(
        Guid hotelId,
        Guid restaurantId,
        List<CategoryData> categories,
        Dictionary<string, Guid> menuMapping,
        BulkUploadMode mode,
        BulkMenuUploadResponse response,
        CancellationToken cancellationToken)
    {
        var categoryMapping = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);

        foreach (var categoryData in categories)
        {
            if (!menuMapping.TryGetValue(categoryData.MenuName, out var menuId))
            {
                response.Errors.Add(new BulkUploadError
                {
                    SheetName = "Categories",
                    RowNumber = categoryData.RowNumber,
                    Field = "MenuName",
                    ErrorMessage = "Menu not found or failed to create",
                    Value = categoryData.MenuName
                });
                response.Statistics.TotalErrors++;
                continue;
            }

            var key = $"{categoryData.MenuName}|{categoryData.CategoryName}";

            var existing = await _writeDb.MenuCategories
                .FirstOrDefaultAsync(c =>
                    c.TenantId == _currentUser.TenantId &&
                    c.MenuId == menuId &&
                    c.Name == categoryData.CategoryName &&
                    c.DeletedAt == null,
                    cancellationToken);

            if (existing != null)
            {
                if (mode == BulkUploadMode.Create)
                {
                    response.Statistics.CategoriesSkipped++;
                    categoryMapping[key] = existing.Id;
                    continue;
                }

                categoryData.ApplyToCategoryEntity(existing);
                existing.UpdatedAt = DateTime.UtcNow;
                existing.UpdatedBy = _currentUser.UserId;

                response.Statistics.CategoriesUpdated++;
                categoryMapping[key] = existing.Id;
            }
            else
            {
                var category = categoryData.ToNewCategoryEntity(_currentUser.TenantId, hotelId, restaurantId, menuId);

                _writeDb.MenuCategories.Add(category);
                await _writeDb.SaveChangesAsync(cancellationToken);

                response.Statistics.CategoriesCreated++;
                categoryMapping[key] = category.Id;
            }
        }

        return categoryMapping;
    }

    private async Task ProcessItemsAsync(
        Guid hotelId,
        Guid restaurantId,
        List<ItemData> items,
        Dictionary<string, Guid> menuMapping,
        Dictionary<string, Guid> categoryMapping,
        BulkUploadMode mode,
        BulkMenuUploadResponse response,
        CancellationToken cancellationToken)
    {
        foreach (var itemData in items)
        {
            if (!menuMapping.TryGetValue(itemData.MenuName, out var menuId))
            {
                response.Errors.Add(new BulkUploadError
                {
                    SheetName = "Items",
                    RowNumber = itemData.RowNumber,
                    Field = "MenuName",
                    ErrorMessage = "Menu not found or failed to create",
                    Value = itemData.MenuName
                });
                response.Statistics.TotalErrors++;
                continue;
            }

            var categoryKey = $"{itemData.MenuName}|{itemData.CategoryName}";
            if (!categoryMapping.TryGetValue(categoryKey, out var categoryId))
            {
                response.Errors.Add(new BulkUploadError
                {
                    SheetName = "Items",
                    RowNumber = itemData.RowNumber,
                    Field = "CategoryName",
                    ErrorMessage = "Category not found or failed to create",
                    Value = itemData.CategoryName
                });
                response.Statistics.TotalErrors++;
                continue;
            }

            var existing = await _writeDb.MenuItems
                .FirstOrDefaultAsync(i =>
                    i.TenantId == _currentUser.TenantId &&
                    i.MenuId == menuId &&
                    i.MenuCategoryId == categoryId &&
                    i.Name == itemData.ItemName &&
                    i.DeletedAt == null,
                    cancellationToken);

            if (existing != null)
            {
                if (mode == BulkUploadMode.Create)
                {
                    response.Statistics.ItemsSkipped++;
                    continue;
                }

                itemData.ApplyToMenuItem(existing);
                existing.UpdatedAt = DateTime.UtcNow;
                existing.UpdatedBy = _currentUser.UserId;
                response.Statistics.ItemsUpdated++;
            }
            else
            {
                var item = itemData.ToNewMenuItemEntity(_currentUser.TenantId, hotelId, restaurantId, menuId, categoryId);
                _writeDb.MenuItems.Add(item);
                response.Statistics.ItemsCreated++;
            }
        }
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
}
