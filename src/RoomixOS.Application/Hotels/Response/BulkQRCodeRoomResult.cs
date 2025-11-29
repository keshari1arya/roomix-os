namespace RoomixOS.Application.Hotels.Response;

/// <summary>
/// Represents the outcome of a bulk QR operation for a specific room.
/// </summary>
public class BulkQRCodeRoomResult
{
    public Guid RoomId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public bool Success { get; set; }
    public bool Skipped { get; set; }
    public string? Message { get; set; }
}

