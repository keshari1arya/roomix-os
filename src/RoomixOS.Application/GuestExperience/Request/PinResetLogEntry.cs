using RoomixOS.Domain.GuestExperience.Enums;

namespace RoomixOS.Application.GuestExperience.Request;

/// <summary>
/// Internal DTO for logging a PIN reset operation
/// </summary>
public class PinResetLogEntry
{
    public Guid HotelId { get; set; }
    public Guid GuestId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public PinResetType ResetType { get; set; }
    public string ResetBy { get; set; } = string.Empty;
    public Guid? ResetByUserId { get; set; }
    public string? Reason { get; set; }
    public bool IsTemporaryPin { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? DeviceType { get; set; }
    public bool Success { get; set; } = true;
    public string? ErrorMessage { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
}

