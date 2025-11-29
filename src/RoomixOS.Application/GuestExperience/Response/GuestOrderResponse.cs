namespace RoomixOS.Application.GuestExperience.Response;

/// <summary>
/// Guest's view of their restaurant order - simplified and guest-friendly
/// </summary>
public class GuestOrderResponse
{
    /// <summary>
    /// Unique identifier for the order
    /// </summary>
    public Guid OrderId { get; set; }
    
    /// <summary>
    /// Order number for guest reference
    /// </summary>
    public string OrderNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Current order status in guest-friendly language
    /// </summary>
    public string Status { get; set; } = string.Empty;
    
    /// <summary>
    /// Guest-friendly status message
    /// </summary>
    public string StatusMessage { get; set; } = string.Empty;
    
    /// <summary>
    /// Total amount for the order
    /// </summary>
    public decimal TotalAmount { get; set; }
    
    /// <summary>
    /// Currency code
    /// </summary>
    public string CurrencyCode { get; set; } = "USD";
    
    /// <summary>
    /// Number of items in the order
    /// </summary>
    public int ItemCount { get; set; }
    
    /// <summary>
    /// When the order was placed
    /// </summary>
    public DateTime PlacedAt { get; set; }
    
    /// <summary>
    /// Estimated delivery time
    /// </summary>
    public DateTime? EstimatedDeliveryAt { get; set; }
    
    /// <summary>
    /// When the order was actually delivered (if completed)
    /// </summary>
    public DateTime? DeliveredAt { get; set; }
    
    /// <summary>
    /// Order type
    /// </summary>
    public string OrderType { get; set; } = "RoomService";
    
    /// <summary>
    /// Special instructions
    /// </summary>
    public string? SpecialInstructions { get; set; }
    
    /// <summary>
    /// List of items in the order
    /// </summary>
    public List<GuestOrderItemResponse> Items { get; set; } = new();
}

