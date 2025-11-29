using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Restaurant.Entities;

/// <summary>
/// Represents a category within a restaurant menu (e.g., Appetizers, Main Courses, Desserts)
/// </summary>
public class MenuCategory : BaseTenantEntity
{
    public Guid MenuId { get; set; }
    public Guid RestaurantId { get; set; }
    public Guid HotelId { get; set; }
    
    /// <summary>
    /// Category name (e.g., "Appetizers", "Main Courses", "Beverages")
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Category description
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Display order within the menu
    /// </summary>
    public int DisplayOrder { get; set; }
    
    /// <summary>
    /// Whether this category is currently visible to guests
    /// </summary>
    public bool IsVisible { get; set; } = true;
    
    /// <summary>
    /// Category image URL or path
    /// </summary>
    public string? ImageUrl { get; set; }
    
    /// <summary>
    /// Category icon or identifier
    /// </summary>
    public string? Icon { get; set; }
    
    /// <summary>
    /// Background color for the category (hex code)
    /// </summary>
    public string? BackgroundColor { get; set; }
    
    /// <summary>
    /// Text color for the category (hex code)
    /// </summary>
    public string? TextColor { get; set; }
    
    // Navigation properties
    public virtual Menu Menu { get; set; } = null!;
    public virtual ICollection<MenuItem> Items { get; set; } = new List<MenuItem>();
    
    // Business methods
    /// <summary>
    /// Gets the count of available items in this category
    /// </summary>
    public int AvailableItemsCount => Items?.Count(i => i.IsAvailable) ?? 0;
    
    /// <summary>
    /// Checks if the category has any available items
    /// </summary>
    public bool HasAvailableItems => AvailableItemsCount > 0;
}
