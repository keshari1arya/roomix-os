namespace RoomixOS.Application.Housekeeping.Requests;

/// <summary>
/// Request DTO for completing a housekeeping request
/// </summary>
public class CompleteRequestRequest
{
    /// <summary>
    /// Optional notes about the completion
    /// </summary>
    public string? CompletionNotes { get; set; }

    /// <summary>
    /// Comma-separated list of delivered items (for amenity requests)
    /// </summary>
    public string? DeliveredItems { get; set; }
}

