using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Response;

public class MenuResponse
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public MenuType Type { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
    public string? ImageUrl { get; set; }
    public int CategoryCount { get; set; }
    public int ItemCount { get; set; }
}



