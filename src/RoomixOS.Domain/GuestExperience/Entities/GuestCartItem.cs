using RoomixOS.Domain.Common;

namespace RoomixOS.Domain.GuestExperience.Entities;

/// <summary>
/// Represents an individual item in a guest's shopping cart
/// </summary>
public class GuestCartItem : BaseTenantEntity
{
    public Guid GuestCartId { get; set; }
    public Guid MenuItemId { get; set; }
    public string NameSnapshot { get; set; } = string.Empty;
    public decimal PriceSnapshot { get; set; }
    public int Quantity { get; set; }
    public string? SpecialInstructions { get; set; }

    // Navigation properties
    public virtual GuestCart Cart { get; set; } = null!;

    // Business methods
    /// <summary>
    /// Gets the total price for this cart item (price * quantity)
    /// </summary>
    public decimal TotalPrice => PriceSnapshot * Quantity;
}

