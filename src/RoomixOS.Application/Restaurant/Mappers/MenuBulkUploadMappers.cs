using System.Text.Json;
using RoomixOS.Application.Restaurant.Models;
using RoomixOS.Domain.Restaurant.Entities;

namespace RoomixOS.Application.Restaurant.Mappers;

public static class MenuBulkUploadMappers
{
    public static Menu ToNewMenuEntity(this MenuData data, Guid tenantId, Guid hotelId, Guid restaurantId)
    {
        var entity = new Menu
        {
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            Name = data.Name,
            Description = data.Description,
            Type = data.ParsedType!.Value,
            IsActive = data.IsActive,
            DisplayOrder = data.DisplayOrder,
            CurrencyCode = data.CurrencyCode ?? "USD",
            ImageUrl = data.ImageUrl
        };

        data.ApplyToMenuEntity(entity);
        return entity;
    }

    public static void ApplyToMenuEntity(this MenuData data, Menu entity)
    {
        entity.Description = data.Description;
        entity.Type = data.ParsedType!.Value;
        entity.IsActive = data.IsActive;
        entity.DisplayOrder = data.DisplayOrder;
        entity.CurrencyCode = data.CurrencyCode ?? "USD";
        entity.ImageUrl = data.ImageUrl;
        entity.AvailableFrom = ParseTimeOrNull(data.AvailableFrom);
        entity.AvailableUntil = ParseTimeOrNull(data.AvailableUntil);
        entity.AvailableDays = SerializeCommaSeparatedList(data.AvailableDays);
    }

    public static MenuCategory ToNewCategoryEntity(
        this CategoryData data,
        Guid tenantId,
        Guid hotelId,
        Guid restaurantId,
        Guid menuId)
    {
        return new MenuCategory
        {
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            Name = data.CategoryName,
            Description = data.Description,
            DisplayOrder = data.DisplayOrder,
            IsVisible = data.IsVisible,
            Icon = data.Icon,
            BackgroundColor = data.BackgroundColor,
            TextColor = data.TextColor,
            ImageUrl = data.ImageUrl
        };
    }

    public static void ApplyToCategoryEntity(this CategoryData data, MenuCategory entity)
    {
        entity.Description = data.Description;
        entity.DisplayOrder = data.DisplayOrder;
        entity.IsVisible = data.IsVisible;
        entity.Icon = data.Icon;
        entity.BackgroundColor = data.BackgroundColor;
        entity.TextColor = data.TextColor;
        entity.ImageUrl = data.ImageUrl;
    }

    public static MenuItem ToNewMenuItemEntity(
        this ItemData data,
        Guid tenantId,
        Guid hotelId,
        Guid restaurantId,
        Guid menuId,
        Guid categoryId)
    {
        var entity = new MenuItem
        {
            TenantId = tenantId,
            HotelId = hotelId,
            RestaurantId = restaurantId,
            MenuId = menuId,
            MenuCategoryId = categoryId,
            Name = data.ItemName
        };

        data.ApplyToMenuItem(entity);
        return entity;
    }

    public static void ApplyToMenuItem(this ItemData data, MenuItem item)
    {
        item.Description = data.Description;
        item.Ingredients = data.Ingredients;
        item.BasePrice = data.ParsedBasePrice!.Value;
        item.RoomServicePrice = data.ParsedRoomServicePrice ?? data.ParsedBasePrice!.Value;
        item.IsAvailable = data.IsAvailable;
        item.StockQuantity = data.ParsedStockQuantity ?? 0;
        item.LowStockThreshold = data.ParsedLowStockThreshold ?? 0;
        item.IsFeatured = data.IsFeatured;
        item.IsSpicy = data.IsSpicy;
        item.SpicyLevel = data.ParsedSpicyLevel ?? 0;
        item.PreparationTimeMinutes = data.ParsedPreparationTimeMinutes ?? 0;
        item.DisplayOrder = data.DisplayOrder;
        // Note: Images must be uploaded separately via asset upload component
        item.Tags = SerializeCommaSeparatedList(data.Tags);
        item.DietaryRestrictions = SerializeCommaSeparatedList(data.DietaryRestrictions);
        item.Allergens = SerializeCommaSeparatedList(data.Allergens);
    }

    private static TimeOnly? ParseTimeOrNull(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        return TimeOnly.TryParse(value, out var parsed) ? parsed : null;
    }

    private static string? SerializeCommaSeparatedList(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var entries = value.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(static entry => entry.Trim())
            .Where(static entry => !string.IsNullOrWhiteSpace(entry))
            .ToList();

        return entries.Count == 0 ? null : JsonSerializer.Serialize(entries);
    }
}
