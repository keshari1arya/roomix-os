using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.Restaurant.Entities;

/// <summary>
/// Represents a single line item within a restaurant order
/// </summary>
public class RestaurantOrderItem : BaseTenantEntity
{
    public Guid RestaurantOrderId { get; set; }
    public Guid MenuItemId { get; set; }
    public Guid HotelId { get; set; }

    /// <summary>
    /// Snapshot of the item name at time of order
    /// </summary>
    public string NameSnapshot { get; set; } = string.Empty;

    /// <summary>
    /// Unit price at time of order
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Quantity ordered
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Line total (UnitPrice * Quantity). Calculated by application layer.
    /// </summary>
    public decimal LineTotal { get; set; }

    /// <summary>
    /// Optional notes (e.g., extra spicy, no onion)
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Per-item prep time estimate (minutes)
    /// </summary>
    public int EstimatedPrepMinutes { get; set; }

    // Navigation (module-local only)
    public virtual RestaurantOrder Order { get; set; } = null!;
    public virtual MenuItem MenuItem { get; set; } = null!;
}



