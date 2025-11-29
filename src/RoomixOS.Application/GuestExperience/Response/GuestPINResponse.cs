namespace RoomixOS.Application.GuestExperience.Response;

/// <summary>
/// Response DTO for guest PIN operations
/// </summary>
public class GuestPINResponse
{
    public Guid Id { get; set; }
    public Guid GuestId { get; set; }
    public Guid HotelId { get; set; }
    public Guid RoomId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string PinCode { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; }
    public string GeneratedBy { get; set; } = string.Empty;
    public int UsageCount { get; set; }
    public DateTime? LastUsedAt { get; set; }
    public string? LastUsedIpAddress { get; set; }
    public GuestLoginSessionResponse? Session { get; set; }
}

