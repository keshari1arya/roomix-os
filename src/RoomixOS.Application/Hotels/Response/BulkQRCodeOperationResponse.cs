using System.Collections.Generic;

namespace RoomixOS.Application.Hotels.Response;

/// <summary>
/// Summary of a bulk QR code operation.
/// </summary>
public class BulkQRCodeOperationResponse
{
    public string Operation { get; set; } = string.Empty;
    public int TotalRooms { get; set; }
    public int ProcessedRooms { get; set; }
    public int Successful { get; set; }
    public int Failed { get; set; }
    public int Skipped { get; set; }
    public List<BulkQRCodeRoomResult> Rooms { get; set; } = new();
}

