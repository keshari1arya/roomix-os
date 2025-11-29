using RoomixOS.Domain.Common;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Domain.Restaurant.Entities;

/// <summary>
/// Represents an individual restaurant within a hotel
/// </summary>
public class Restaurant : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    
    /// <summary>
    /// Restaurant name (e.g., "Chinese Garden", "Continental Dining", "Rooftop Bar")
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Restaurant description
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Restaurant code/identifier (unique within hotel, e.g., "CHN", "CONT", "ROOF")
    /// </summary>
    public string Code { get; set; } = string.Empty;
    
    /// <summary>
    /// Type of restaurant (MainDining, Specialty, RoomService, etc.)
    /// </summary>
    public RestaurantType Type { get; set; }
    
    /// <summary>
    /// Primary cuisine type served by this restaurant
    /// </summary>
    public CuisineType CuisineType { get; set; }
    
    /// <summary>
    /// Whether the restaurant is currently active and operational
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Restaurant opening time
    /// </summary>
    public TimeOnly? OpeningTime { get; set; }
    
    /// <summary>
    /// Restaurant closing time
    /// </summary>
    public TimeOnly? ClosingTime { get; set; }
    
    /// <summary>
    /// Days of the week when the restaurant operates (JSON array)
    /// </summary>
    public string? OperatingDays { get; set; }
    
    /// <summary>
    /// Maximum seating capacity
    /// </summary>
    public int SeatingCapacity { get; set; }
    
    /// <summary>
    /// Restaurant location within the hotel (e.g., "Ground Floor", "Rooftop", "Lobby Level")
    /// </summary>
    public string? Location { get; set; }
    
    /// <summary>
    /// Restaurant contact phone number
    /// </summary>
    public string? ContactPhone { get; set; }
    
    /// <summary>
    /// Restaurant contact email address
    /// </summary>
    public string? ContactEmail { get; set; }
    
    /// <summary>
    /// Restaurant main image asset ID
    /// </summary>
    public Guid? ImageAssetId { get; set; }
    
    /// <summary>
    /// Restaurant logo asset ID
    /// </summary>
    public Guid? LogoAssetId { get; set; }
    
    /// <summary>
    /// Display order for sorting restaurants within a hotel
    /// </summary>
    public int DisplayOrder { get; set; }
    
    /// <summary>
    /// Whether this restaurant accepts advance reservations
    /// </summary>
    public bool AcceptsReservations { get; set; } = false;
    
    /// <summary>
    /// Whether this restaurant provides room service
    /// </summary>
    public bool AllowsRoomService { get; set; } = true;
    
    /// <summary>
    /// Additional restaurant metadata as JSON
    /// </summary>
    public string? Metadata { get; set; }
    
    // Navigation properties
    public virtual ICollection<Menu> Menus { get; set; } = new List<Menu>();
    public virtual ICollection<RestaurantOrder> Orders { get; set; } = new List<RestaurantOrder>();
    
    // Business methods
    /// <summary>
    /// Checks if the restaurant is currently open based on operating hours and days
    /// </summary>
    public bool IsOpenNow()
    {
        if (!IsActive) return false;
        
        var now = DateTime.Now;
        var currentTime = TimeOnly.FromDateTime(now);
        var currentDay = now.DayOfWeek.ToString();
        
        // Check operating hours
        if (OpeningTime.HasValue && currentTime < OpeningTime.Value)
            return false;
            
        if (ClosingTime.HasValue && currentTime > ClosingTime.Value)
            return false;
        
        // Check operating days
        if (!string.IsNullOrEmpty(OperatingDays))
        {
            // Simple contains check - in production, this would parse JSON properly
            if (!OperatingDays.Contains(currentDay))
                return false;
        }
        
        return true;
    }
    
    /// <summary>
    /// Gets the count of active menus for this restaurant
    /// </summary>
    public int ActiveMenusCount => Menus?.Count(m => m.IsActive) ?? 0;
    
    /// <summary>
    /// Checks if the restaurant has any active menus
    /// </summary>
    public bool HasActiveMenus => ActiveMenusCount > 0;
    
    /// <summary>
    /// Gets the total number of menu items across all menus
    /// </summary>
    public int TotalMenuItemsCount => Menus?.SelectMany(m => m.Items).Count() ?? 0;
}