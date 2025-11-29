using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.GuestExperience.Entities;

/// <summary>
/// Represents a guest's shopping cart for restaurant orders
/// </summary>
public class GuestCart : BaseTenantEntity
{
    public Guid GuestId { get; set; }
    public Guid HotelId { get; set; }
    public Guid? MenuId { get; set; } // Current selected menu
    public string? SpecialInstructions { get; set; }
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; } // Auto-cleanup after 48 hours

    // Order placement tracking
    public bool IsOrdered { get; set; } = false;
    public DateTime? OrderedAt { get; set; }
    public Guid? RestaurantOrderId { get; set; } // Link to created restaurant order
    public string? OrderNumber { get; set; } // Copy of restaurant order number for quick reference

    // Navigation properties
    public virtual Guest Guest { get; set; } = null!;
    public virtual ICollection<GuestCartItem> Items { get; set; } = new List<GuestCartItem>();
}

