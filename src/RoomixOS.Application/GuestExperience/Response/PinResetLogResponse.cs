using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Application.GuestExperience.Response;

/// <summary>
/// Response DTO for PIN reset log entry
/// </summary>
public class PinResetLogResponse
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public Guid GuestId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public PinResetType ResetType { get; set; }
    public string ResetBy { get; set; } = string.Empty;
    public Guid? ResetByUserId { get; set; }
    public string? Reason { get; set; }
    public bool IsTemporaryPin { get; set; }
    public DateTime ResetAt { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? DeviceType { get; set; }
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public string? Metadata { get; set; }
    public DateTime CreatedAt { get; set; }
}

