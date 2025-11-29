namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Breakdown by request type
/// </summary>
public sealed class RequestTypeBreakdown
{
    /// <summary>
    /// Cleaning request metrics
    /// </summary>
    public RequestTypeMetrics Cleaning { get; init; } = new();

    /// <summary>
    /// Amenity request metrics
    /// </summary>
    public RequestTypeMetrics Amenity { get; init; } = new();
}

