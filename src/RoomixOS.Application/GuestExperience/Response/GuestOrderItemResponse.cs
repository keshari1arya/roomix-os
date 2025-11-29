namespace RoomixOS.Application.GuestExperience.Response;

/// <summary>
/// Simplified order item for guest view
/// </summary>
public class GuestOrderItemResponse
{
    /// <summary>
    /// Item name
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Quantity ordered
    /// </summary>
    public int Quantity { get; set; }
    
    /// <summary>
    /// Unit price
    /// </summary>
    public decimal UnitPrice { get; set; }
    
    /// <summary>
    /// Total price for this line item
    /// </summary>
    public decimal LineTotal { get; set; }
    
    /// <summary>
    /// Any special notes for this item
    /// </summary>
    public string? Notes { get; set; }
}