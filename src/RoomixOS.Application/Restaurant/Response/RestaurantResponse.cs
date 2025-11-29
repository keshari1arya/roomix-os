using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Response;

/// <summary>
/// Response DTO for Restaurant entity
/// </summary>
public class RestaurantResponse
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Code { get; set; } = string.Empty;
    public RestaurantType Type { get; set; }
    public CuisineType CuisineType { get; set; }
    public bool IsActive { get; set; }
    public TimeOnly? OpeningTime { get; set; }
    public TimeOnly? ClosingTime { get; set; }
    public int SeatingCapacity { get; set; }
    public string? Location { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public Guid? ImageAssetId { get; set; }
    public Guid? LogoAssetId { get; set; }
    public string? ImageUrl { get; set; }
    public string? LogoUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool AcceptsReservations { get; set; }
    public bool AllowsRoomService { get; set; }
    public int MenuCount { get; set; }
    public bool IsOpenNow { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}