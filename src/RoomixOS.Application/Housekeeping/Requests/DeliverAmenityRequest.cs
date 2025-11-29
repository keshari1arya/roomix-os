namespace RoomixOS.Application.Housekeeping.Requests;

/// <summary>
/// Request DTO for delivering amenities
/// </summary>
public class DeliverAmenityRequest
{
    /// <summary>
    /// Items delivered (comma-separated values)
    /// Example: "Bath Towel, Shampoo, Toilet Paper"
    /// </summary>
    public string DeliveredItems { get; set; } = string.Empty;
}

