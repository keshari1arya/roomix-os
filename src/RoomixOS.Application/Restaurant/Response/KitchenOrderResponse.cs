using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Response;

public class KitchenOrderResponse
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public OrderStatus Status { get; set; }
    public OrderType OrderType { get; set; }
    public int Priority { get; set; }
    public DateTime PlacedAt { get; set; }
    public string? Notes { get; set; }
    public List<KitchenOrderItemResponse> Items { get; set; } = new();
}
