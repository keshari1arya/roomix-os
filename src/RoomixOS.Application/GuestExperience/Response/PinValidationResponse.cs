namespace RoomixOS.Application.GuestExperience.Response;

/// <summary>
/// Response DTO for PIN validation
/// </summary>
public class PinValidationResponse
{
    public bool IsValid { get; set; }
    public string? Message { get; set; }
    public GuestLoginSessionResponse? Session { get; set; }
    public string? AccessToken { get; set; }
    public DateTime? TokenExpiresAt { get; set; }
    public Guid? HotelId { get; set; }
    public Guid? RoomId { get; set; }
    public Guid? GuestId { get; set; }
    public Guid? TenantId { get; set; }
    
    /// <summary>
    /// Whether the PIN is temporary and must be reset by guest before accessing the dashboard
    /// </summary>
    public bool RequiresPinReset { get; set; }
}

