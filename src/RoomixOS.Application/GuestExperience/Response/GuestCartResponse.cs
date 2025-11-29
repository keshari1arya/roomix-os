namespace RoomixOS.Application.GuestExperience.Response;

public class GuestCartResponse
{
    public Guid Id { get; set; }
    public Guid GuestId { get; set; }
    public Guid HotelId { get; set; }
    public Guid? MenuId { get; set; }
    public string? SpecialInstructions { get; set; }
    public DateTime LastUpdatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsExpired { get; set; }
    public int TotalItemCount { get; set; }
    public decimal TotalPrice { get; set; }
    public List<GuestCartItemResponse> Items { get; set; } = new();
}
