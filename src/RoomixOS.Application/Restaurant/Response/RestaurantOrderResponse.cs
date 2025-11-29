using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Response;

public class RestaurantOrderResponse
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public Guid MenuId { get; set; }
    public OrderType OrderType { get; set; }
    public OrderStatus Status { get; set; }
    public int Priority { get; set; }
    public decimal TotalAmount { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public string? Notes { get; set; }
    public int EstimatedPrepMinutes { get; set; }
    public DateTime PlacedAt { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime? ReadyAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public List<RestaurantOrderItemResponse> Items { get; set; } = new();
}



