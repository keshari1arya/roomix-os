using RoomixOS.Domain.Common;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Domain.Restaurant.Entities;

/// <summary>
/// Tracks all inventory-related events for menu items
/// Enables waste tracking, consumption analytics, and stock management
/// </summary>
public class InventoryEventLog : BaseTenantEntity
{
    public Guid MenuItemId { get; set; }
    public Guid HotelId { get; set; }
    public Guid RestaurantId { get; set; }

    public InventoryEventType EventType { get; set; }

    // Stock tracking
    /// <summary>
    /// Stock quantity before this event
    /// </summary>
    public int PreviousQuantity { get; set; }

    /// <summary>
    /// Stock quantity after this event
    /// </summary>
    public int NewQuantity { get; set; }

    /// <summary>
    /// Change in quantity (positive for additions, negative for consumption)
    /// </summary>
    public int QuantityChange { get; set; }

    // Context - what triggered this event
    /// <summary>
    /// Order ID if stock was consumed for an order
    /// </summary>
    public Guid? OrderId { get; set; }

    /// <summary>
    /// Staff ID for manual adjustments
    /// </summary>
    public Guid? StaffId { get; set; }

    /// <summary>
    /// Reason for the inventory change
    /// </summary>
    public string? Reason { get; set; }

    public DateTime EventTimestamp { get; set; } = DateTime.UtcNow;

    // Waste tracking
    /// <summary>
    /// Whether this event represents waste/loss
    /// </summary>
    public bool IsWaste { get; set; }

    /// <summary>
    /// Reason for waste if applicable (expired, damaged, spilled, etc.)
    /// </summary>
    public string? WasteReason { get; set; }

    /// <summary>
    /// Estimated cost of waste (quantity * unit price)
    /// </summary>
    public decimal? WasteCost { get; set; }

    // Supplier/Batch tracking (optional)
    /// <summary>
    /// Supplier name for stock additions
    /// </summary>
    public string? SupplierName { get; set; }

    /// <summary>
    /// Batch number for traceability
    /// </summary>
    public string? BatchNumber { get; set; }

    /// <summary>
    /// Expiry date for perishable items
    /// </summary>
    public DateTime? ExpiryDate { get; set; }

    /// <summary>
    /// Additional metadata as JSON
    /// </summary>
    public string? Metadata { get; set; }

    // Navigation properties
    public virtual MenuItem MenuItem { get; set; } = null!;
    public virtual RestaurantOrder? Order { get; set; }

    // Business methods
    /// <summary>
    /// Determines if this was a stock reduction event
    /// </summary>
    public bool IsStockReduction => QuantityChange < 0;

    /// <summary>
    /// Determines if this was a stock addition event
    /// </summary>
    public bool IsStockAddition => QuantityChange > 0;

    /// <summary>
    /// Checks if the event resulted in low stock
    /// </summary>
    public bool ResultedInLowStock(int lowStockThreshold)
    {
        return NewQuantity > 0 && NewQuantity <= lowStockThreshold;
    }

    /// <summary>
    /// Checks if the event resulted in out of stock
    /// </summary>
    public bool ResultedInOutOfStock => NewQuantity == 0;
}
