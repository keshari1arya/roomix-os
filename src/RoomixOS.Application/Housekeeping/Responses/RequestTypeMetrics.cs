namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Metrics for a specific request type
/// </summary>
public sealed class RequestTypeMetrics
{
    /// <summary>
    /// Total count
    /// </summary>
    public int Count { get; init; }

    /// <summary>
    /// Average completion time (minutes)
    /// </summary>
    public decimal? AvgCompletionTime { get; init; }

    /// <summary>
    /// Average rating
    /// </summary>
    public decimal? AvgRating { get; init; }
}

