namespace RoomixOS.Application.GuestExperience.Response;

/// <summary>
/// Response returned when a guest successfully places an order from their cart
/// </summary>
public class OrderPlacedResponse
{
    /// <summary>
    /// Unique identifier for the placed order
    /// </summary>
    public Guid OrderId { get; set; }
    
    /// <summary>
    /// Order number for guest reference (e.g., "ORD-001234")
    /// </summary>
    public string OrderNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Total amount for the order
    /// </summary>
    public decimal TotalAmount { get; set; }
    
    /// <summary>
    /// Currency code for the order
    /// </summary>
    public string CurrencyCode { get; set; } = "USD";
    
    /// <summary>
    /// Number of items in the order
    /// </summary>
    public int ItemCount { get; set; }
    
    /// <summary>
    /// Estimated preparation time in minutes
    /// </summary>
    public int EstimatedPrepTimeMinutes { get; set; }
    
    /// <summary>
    /// When the order was placed
    /// </summary>
    public DateTime PlacedAt { get; set; }
    
    /// <summary>
    /// Expected delivery/ready time
    /// </summary>
    public DateTime? EstimatedReadyAt { get; set; }
    
    /// <summary>
    /// Current order status
    /// </summary>
    public string Status { get; set; } = "Pending";
    
    /// <summary>
    /// Room number for delivery
    /// </summary>
    public string RoomNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Order type (RoomService, DineIn, Takeout)
    /// </summary>
    public string OrderType { get; set; } = "RoomService";
    
    /// <summary>
    /// Special instructions included with the order
    /// </summary>
    public string? SpecialInstructions { get; set; }
    
    /// <summary>
    /// Contact information for delivery
    /// </summary>
    public string? ContactPhone { get; set; }
    
    /// <summary>
    /// Success message for the guest
    /// </summary>
    public string Message { get; set; } = "Your order has been placed successfully!";
}