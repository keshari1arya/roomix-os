using RoomixOS.Domain.Common;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Domain.Restaurant.Entities;

/// <summary>
/// Represents a restaurant menu for a specific restaurant within a hotel
/// </summary>
public class Menu : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public Guid RestaurantId { get; set; }
    
    /// <summary>
    /// Menu name (e.g., "Main Menu", "Breakfast Menu", "Room Service Menu")
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Menu description
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Menu type (breakfast, lunch, dinner, room service, etc.)
    /// </summary>
    public MenuType Type { get; set; }
    
    /// <summary>
    /// Whether this menu is currently active and available to guests
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Time when this menu becomes available (e.g., 06:00 for breakfast)
    /// </summary>
    public TimeOnly? AvailableFrom { get; set; }
    
    /// <summary>
    /// Time when this menu stops being available (e.g., 11:00 for breakfast)
    /// </summary>
    public TimeOnly? AvailableUntil { get; set; }
    
    /// <summary>
    /// Days of the week when this menu is available
    /// </summary>
    public string? AvailableDays { get; set; } // JSON array of days
    
    /// <summary>
    /// Display order for menu sorting
    /// </summary>
    public int DisplayOrder { get; set; }
    
    /// <summary>
    /// Currency code for pricing (e.g., USD, EUR)
    /// </summary>
    public string CurrencyCode { get; set; } = "USD";
    
    /// <summary>
    /// Menu image URL or path
    /// </summary>
    public string? ImageUrl { get; set; }
    
    /// <summary>
    /// Additional menu metadata as JSON
    /// </summary>
    public string? Metadata { get; set; }
    
    // Navigation properties
    public virtual Restaurant Restaurant { get; set; } = null!;
    public virtual ICollection<MenuCategory> Categories { get; set; } = new List<MenuCategory>();
    public virtual ICollection<MenuItem> Items { get; set; } = new List<MenuItem>();
    public virtual ICollection<RestaurantOrder> Orders { get; set; } = new List<RestaurantOrder>();
    
    // Business methods
    /// <summary>
    /// Checks if the menu is currently available based on time and day
    /// </summary>
    public bool IsAvailableNow()
    {
        if (!IsActive) return false;
        
        var now = DateTime.Now;
        var currentTime = TimeOnly.FromDateTime(now);
        var currentDay = now.DayOfWeek.ToString();
        
        // Check time availability
        if (AvailableFrom.HasValue && currentTime < AvailableFrom.Value)
            return false;
            
        if (AvailableUntil.HasValue && currentTime > AvailableUntil.Value)
            return false;
        
        // Check day availability
        if (!string.IsNullOrEmpty(AvailableDays))
        {
            // Simple contains check - in production, this would parse JSON properly
            if (!AvailableDays.Contains(currentDay))
                return false;
        }
        
        return true;
    }
    
    /// <summary>
    /// Gets active menu items count
    /// </summary>
    public int ActiveItemsCount => Items?.Count(i => i.IsAvailable) ?? 0;
}
