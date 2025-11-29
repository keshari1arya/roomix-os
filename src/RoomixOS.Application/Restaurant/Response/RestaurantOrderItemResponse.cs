namespace RoomixOS.Application.Restaurant.Response;

public class RestaurantOrderItemResponse
{
    public Guid Id { get; set; }
    public Guid MenuItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
    public string? Notes { get; set; }
    public int EstimatedPrepMinutes { get; set; }
}



