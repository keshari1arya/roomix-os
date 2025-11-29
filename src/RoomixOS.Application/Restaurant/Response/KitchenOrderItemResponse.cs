namespace RoomixOS.Application.Restaurant.Response;

public class KitchenOrderItemResponse
{
    public Guid MenuItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int EstimatedPrepMinutes { get; set; }
}



