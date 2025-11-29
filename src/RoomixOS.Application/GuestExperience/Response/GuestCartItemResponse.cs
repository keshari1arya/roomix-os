namespace RoomixOS.Application.GuestExperience.Response;

public class GuestCartItemResponse
{
    public Guid Id { get; set; }
    public Guid MenuItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string? SpecialInstructions { get; set; }
    public decimal TotalPrice { get; set; }
}
