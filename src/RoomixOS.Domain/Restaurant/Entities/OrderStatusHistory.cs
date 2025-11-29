using RoomixOS.Domain.Common;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Domain.Restaurant.Entities;

/// <summary>
/// Status change audit record for a restaurant order
/// </summary>
public class OrderStatusHistory : BaseTenantEntity
{
    public Guid RestaurantOrderId { get; set; }

    public OrderStatus? FromStatus { get; set; }
    public OrderStatus ToStatus { get; set; }

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Staff actor who made the change (no cross-schema navigation)
    /// </summary>
    public Guid? ChangedByStaffId { get; set; }

    public string? Reason { get; set; }

    // Navigation
    public virtual RestaurantOrder Order { get; set; } = null!;
}



