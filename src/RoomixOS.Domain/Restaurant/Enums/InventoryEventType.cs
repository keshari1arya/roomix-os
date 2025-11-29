namespace RoomixOS.Domain.Restaurant.Enums;

/// <summary>
/// Types of inventory-related events for tracking stock movements
/// </summary>
public enum InventoryEventType
{
    StockAdded = 1,
    StockConsumed = 2,
    StockAdjusted = 3,
    StockWasted = 4,
    LowStockAlert = 5,
    OutOfStock = 6,
    StockRestored = 7,
    ManualAdjustment = 8
}
