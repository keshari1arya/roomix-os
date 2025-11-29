using RoomixOS.Domain.Common;
using RoomixOS.Domain.Laundry.Enums;

namespace RoomixOS.Domain.Laundry.Entities;

/// <summary>
/// Individual items in a laundry request
/// </summary>
public class LaundryItem : BaseTenantEntity
{
    /// <summary>
    /// Reference to the parent laundry request
    /// </summary>
    public Guid LaundryRequestId { get; set; }

    /// <summary>
    /// Name/description of the item
    /// </summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>
    /// Type of laundry item
    /// </summary>
    public LaundryItemType ItemType { get; set; }

    /// <summary>
    /// Quantity of this item
    /// </summary>
    public int Quantity { get; set; } = 1;

    /// <summary>
    /// Whether this item requires special care (48-hour processing)
    /// </summary>
    public bool RequiresSpecialCare { get; set; }

    /// <summary>
    /// Declared value for this item (max $200 per item)
    /// </summary>
    public decimal DeclaredValue { get; set; }

    /// <summary>
    /// Photo URL of the item (for documentation)
    /// </summary>
    public string? PhotoUrl { get; set; }

    /// <summary>
    /// Current status of this item
    /// </summary>
    public LaundryItemStatus Status { get; set; } = LaundryItemStatus.Pending;

    /// <summary>
    /// Notes specific to this item
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Navigation property to parent request
    /// </summary>
    public virtual LaundryRequest? LaundryRequest { get; set; }
}

