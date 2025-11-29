namespace RoomixOS.Application.Restaurant.Response;

public class MenuItemResponse
{
    public Guid Id { get; set; }
    public Guid MenuId { get; set; }
    public Guid MenuCategoryId { get; set; }
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Ingredients { get; set; }
    public decimal BasePrice { get; set; }
    public decimal RoomServicePrice { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsSpicy { get; set; }
    public int SpicyLevel { get; set; }
    public int PreparationTimeMinutes { get; set; }
    public int DisplayOrder { get; set; }
    public Guid? ImageAssetId { get; set; }
    public Guid? ThumbnailAssetId { get; set; }
    public string? ImageUrl { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? DietaryRestrictions { get; set; }
    public string? Allergens { get; set; }
}
