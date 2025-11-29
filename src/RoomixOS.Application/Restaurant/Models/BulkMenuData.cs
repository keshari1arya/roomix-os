using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Models;

public class BulkMenuData
{
    public List<MenuData> Menus { get; set; } = new();
    public List<CategoryData> Categories { get; set; } = new();
    public List<ItemData> Items { get; set; } = new();
}

public class MenuData
{
    public int RowNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Type { get; set; } = string.Empty;
    public MenuType? ParsedType { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
    public string? CurrencyCode { get; set; }
    public string? AvailableFrom { get; set; }
    public string? AvailableUntil { get; set; }
    public string? AvailableDays { get; set; }
    public string? ImageUrl { get; set; }
}

public class CategoryData
{
    public int RowNumber { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsVisible { get; set; } = true;
    public string? Icon { get; set; }
    public string? BackgroundColor { get; set; }
    public string? TextColor { get; set; }
    public string? ImageUrl { get; set; }
}

public class ItemData
{
    public int RowNumber { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Ingredients { get; set; }
    public string BasePrice { get; set; } = string.Empty;
    public decimal? ParsedBasePrice { get; set; }
    public string? RoomServicePrice { get; set; }
    public decimal? ParsedRoomServicePrice { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string? StockQuantity { get; set; }
    public int? ParsedStockQuantity { get; set; }
    public string? LowStockThreshold { get; set; }
    public int? ParsedLowStockThreshold { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsSpicy { get; set; }
    public string? SpicyLevel { get; set; }
    public int? ParsedSpicyLevel { get; set; }
    public string? PreparationTimeMinutes { get; set; }
    public int? ParsedPreparationTimeMinutes { get; set; }
    public int DisplayOrder { get; set; }
    public string? Tags { get; set; }
    public string? DietaryRestrictions { get; set; }
    public string? Allergens { get; set; }
    public string? ImageUrl { get; set; }
    public string? ThumbnailUrl { get; set; }
}
