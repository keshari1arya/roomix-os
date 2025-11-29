using RoomixOS.Domain.Common;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Domain.Restaurant.Entities;

/// <summary>
/// Represents an individual item on a restaurant menu
/// </summary>
public class MenuItem : BaseTenantEntity
{
    public Guid MenuId { get; set; }
    public Guid MenuCategoryId { get; set; }
    public Guid RestaurantId { get; set; }
    public Guid HotelId { get; set; }
    
    /// <summary>
    /// Item name (e.g., "Grilled Salmon", "Caesar Salad")
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Detailed description of the item
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Brief ingredients list
    /// </summary>
    public string? Ingredients { get; set; }
    
    /// <summary>
    /// Base price for dine-in (restaurant price)
    /// </summary>
    public decimal BasePrice { get; set; }
    
    /// <summary>
    /// Room service price (typically higher than base price)
    /// </summary>
    public decimal RoomServicePrice { get; set; }
    
    /// <summary>
    /// Currency code for pricing
    /// </summary>
    public string CurrencyCode { get; set; } = "USD";
    
    /// <summary>
    /// Whether the item is currently available
    /// </summary>
    public bool IsAvailable { get; set; } = true;
    
    /// <summary>
    /// Whether the item is featured/recommended
    /// </summary>
    public bool IsFeatured { get; set; }
    
    /// <summary>
    /// Whether the item is spicy
    /// </summary>
    public bool IsSpicy { get; set; }
    
    /// <summary>
    /// Spiciness level (1-5, where 5 is very spicy)
    /// </summary>
    public int SpicyLevel { get; set; }
    
    /// <summary>
    /// Preparation time in minutes
    /// </summary>
    public int PreparationTimeMinutes { get; set; }
    
    /// <summary>
    /// Display order within the category
    /// </summary>
    public int DisplayOrder { get; set; }
    
    /// <summary>
    /// Asset ID for high-resolution image
    /// </summary>
    public Guid? ImageAssetId { get; set; }
    
    /// <summary>
    /// Asset ID for thumbnail image
    /// </summary>
    public Guid? ThumbnailAssetId { get; set; }
    
    /// <summary>
    /// Dietary restrictions as JSON array (vegetarian, vegan, gluten-free, etc.)
    /// </summary>
    public string? DietaryRestrictions { get; set; }
    
    /// <summary>
    /// Allergen information as JSON array (nuts, dairy, eggs, etc.)
    /// </summary>
    public string? Allergens { get; set; }
    
    /// <summary>
    /// Nutritional information as JSON object
    /// </summary>
    public string? NutritionalInfo { get; set; }
    
    /// <summary>
    /// Current stock quantity (0 = out of stock)
    /// </summary>
    public int StockQuantity { get; set; } = 999; // Default to high number
    
    /// <summary>
    /// Minimum stock level for low stock alerts
    /// </summary>
    public int LowStockThreshold { get; set; } = 10;
    
    /// <summary>
    /// Item tags for filtering and search
    /// </summary>
    public string? Tags { get; set; }
    
    /// <summary>
    /// Additional item metadata as JSON
    /// </summary>
    public string? Metadata { get; set; }
    
    // Navigation properties
    public virtual Menu Menu { get; set; } = null!;
    public virtual MenuCategory Category { get; set; } = null!;
    public virtual ICollection<RestaurantOrderItem> OrderItems { get; set; } = new List<RestaurantOrderItem>();
    
    // Business methods
    /// <summary>
    /// Gets the appropriate price based on order type
    /// </summary>
    public decimal GetPrice(OrderType orderType)
    {
        return orderType switch
        {
            OrderType.RoomService => RoomServicePrice > 0 ? RoomServicePrice : BasePrice,
            OrderType.DineIn => BasePrice,
            OrderType.Takeout => BasePrice,
            _ => BasePrice
        };
    }
    
    /// <summary>
    /// Checks if the item is in stock
    /// </summary>
    public bool IsInStock => StockQuantity > 0;
    
    /// <summary>
    /// Checks if the item is low on stock
    /// </summary>
    public bool IsLowStock => StockQuantity <= LowStockThreshold && StockQuantity > 0;
    
    /// <summary>
    /// Checks if the item is available for ordering (both available and in stock)
    /// </summary>
    public bool IsOrderable => IsAvailable && IsInStock;
    
    /// <summary>
    /// Reduces stock quantity when item is ordered
    /// </summary>
    public bool ConsumeStock(int quantity = 1)
    {
        if (StockQuantity >= quantity)
        {
            StockQuantity -= quantity;
            return true;
        }
        return false;
    }
    
    /// <summary>
    /// Restores stock quantity (e.g., when order is cancelled)
    /// </summary>
    public void RestoreStock(int quantity = 1)
    {
        StockQuantity += quantity;
    }
}
