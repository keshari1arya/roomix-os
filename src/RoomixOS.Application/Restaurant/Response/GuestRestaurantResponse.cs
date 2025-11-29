using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Response;

/// <summary>
/// Guest-facing view of restaurant information
/// </summary>
public class GuestRestaurantResponse
{
    public Guid RestaurantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Code { get; set; } = string.Empty;
    public RestaurantType Type { get; set; }
    public CuisineType CuisineType { get; set; }
    public string? Location { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? ImageUrl { get; set; }
    public string? LogoUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool AcceptsReservations { get; set; }
    public bool AllowsRoomService { get; set; }
    public int MenuCount { get; set; }
    public bool IsOpenNow { get; set; }
    public string? OpeningTime { get; set; }
    public string? ClosingTime { get; set; }
    public int SeatingCapacity { get; set; }
    
    /// <summary>
    /// Guest-friendly restaurant type label
    /// </summary>
    public string TypeLabel { get; set; } = string.Empty;
    
    /// <summary>
    /// Guest-friendly cuisine type label
    /// </summary>
    public string CuisineLabel { get; set; } = string.Empty;
    
    /// <summary>
    /// Current operational status message
    /// </summary>
    public string StatusMessage { get; set; } = string.Empty;
}