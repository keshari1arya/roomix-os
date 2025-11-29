using RoomixOS.Domain.Common;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Domain.Restaurant.Entities;

/// <summary>
/// Tracks all changes to menus and menu items for audit and analytics
/// Enables tracking of price changes, availability changes, and menu evolution over time
/// </summary>
public class MenuChangeLog : BaseTenantEntity
{
    public Guid HotelId { get; set; }
    public Guid? MenuId { get; set; }
    public Guid? MenuItemId { get; set; }
    public Guid? RestaurantId { get; set; }

    public MenuChangeType ChangeType { get; set; }

    /// <summary>
    /// Type of entity being changed: Menu, MenuItem, MenuCategory
    /// </summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>
    /// Name of the field that changed (e.g., BasePrice, IsAvailable, Name)
    /// </summary>
    public string FieldName { get; set; } = string.Empty;

    /// <summary>
    /// Previous value before change (stored as string, can be parsed)
    /// </summary>
    public string? OldValue { get; set; }

    /// <summary>
    /// New value after change (stored as string, can be parsed)
    /// </summary>
    public string? NewValue { get; set; }

    // Actor
    public Guid ChangedByStaffId { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    // Additional context
    /// <summary>
    /// Optional reason for the change (e.g., "Seasonal price adjustment")
    /// </summary>
    public string? ChangeReason { get; set; }

    /// <summary>
    /// Additional metadata as JSON for complex changes
    /// </summary>
    public string? Metadata { get; set; }

    // Navigation properties
    public virtual Menu? Menu { get; set; }
    public virtual MenuItem? MenuItem { get; set; }
    public virtual Restaurant? Restaurant { get; set; }

    // Business methods
    /// <summary>
    /// Determines if this is a price change
    /// </summary>
    public bool IsPriceChange => ChangeType == MenuChangeType.PriceChanged ||
                                  FieldName.Contains("Price", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Determines if this is an availability change
    /// </summary>
    public bool IsAvailabilityChange => ChangeType == MenuChangeType.AvailabilityChanged ||
                                         FieldName.Contains("Available", StringComparison.OrdinalIgnoreCase) ||
                                         FieldName.Contains("Active", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Gets the price change amount (if applicable)
    /// </summary>
    public decimal? GetPriceChangeDelta()
    {
        if (!IsPriceChange) return null;

        if (decimal.TryParse(OldValue, out var oldPrice) &&
            decimal.TryParse(NewValue, out var newPrice))
        {
            return newPrice - oldPrice;
        }

        return null;
    }

    /// <summary>
    /// Gets the price change percentage (if applicable)
    /// </summary>
    public decimal? GetPriceChangePercentage()
    {
        if (!IsPriceChange) return null;

        if (decimal.TryParse(OldValue, out var oldPrice) &&
            decimal.TryParse(NewValue, out var newPrice) &&
            oldPrice != 0)
        {
            return ((newPrice - oldPrice) / oldPrice) * 100;
        }

        return null;
    }
}
