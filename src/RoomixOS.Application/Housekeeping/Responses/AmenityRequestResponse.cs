namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Detailed response for amenity requests
/// </summary>
public class AmenityRequestResponse : HousekeepingRequestResponse
{
    public Guid AmenityRequestId { get; set; }
    public string RequestedItems { get; set; } = string.Empty;
    public string? DeliveredItems { get; set; }
}

