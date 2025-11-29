namespace RoomixOS.Application.Hotels.Response;

/// <summary>
/// Response for bulk room creation operation
/// </summary>
public class BulkCreateRoomsResponse
{
    /// <summary>
    /// Total number of rooms requested to be created
    /// </summary>
    public int TotalRequested { get; set; }

    /// <summary>
    /// Number of rooms successfully created
    /// </summary>
    public int Successful { get; set; }

    /// <summary>
    /// Number of rooms that failed to create
    /// </summary>
    public int Failed { get; set; }

    /// <summary>
    /// Detailed results for each room creation attempt
    /// </summary>
    public List<BulkCreateRoomResult> Results { get; set; } = new();
}

/// <summary>
/// Result for a single room creation attempt
/// </summary>
public class BulkCreateRoomResult
{
    /// <summary>
    /// Room number that was attempted
    /// </summary>
    public string RoomNumber { get; set; } = string.Empty;

    /// <summary>
    /// Whether the room was successfully created
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// ID of the created room (if successful)
    /// </summary>
    public Guid? RoomId { get; set; }

    /// <summary>
    /// Error message if creation failed
    /// </summary>
    public string? Error { get; set; }
}

