namespace RoomixOS.Application.Restaurant.Response;

public class MenuCategoryResponse
{
    public Guid Id { get; set; }
    public Guid MenuId { get; set; }
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsVisible { get; set; }
    public string? ImageUrl { get; set; }
    public string? Icon { get; set; }
}
