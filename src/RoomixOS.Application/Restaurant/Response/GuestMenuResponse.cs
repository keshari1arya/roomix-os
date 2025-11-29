namespace RoomixOS.Application.Restaurant.Response;

public class GuestMenuResponse
{
    public Guid MenuId { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public List<GuestMenuCategoryResponse> Categories { get; set; } = new();
    public List<GuestMenuItemResponse> Items { get; set; } = new();
}



