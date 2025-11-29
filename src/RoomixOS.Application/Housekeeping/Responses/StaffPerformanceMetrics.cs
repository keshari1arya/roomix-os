namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Staff performance metrics
/// </summary>
public sealed class StaffPerformanceMetrics
{
    /// <summary>
    /// Staff user ID
    /// </summary>
    public Guid StaffUserId { get; init; }

    /// <summary>
    /// Staff name
    /// </summary>
    public string StaffName { get; init; } = string.Empty;

    /// <summary>
    /// Number of requests completed
    /// </summary>
    public int RequestsCompleted { get; init; }

    /// <summary>
    /// Average completion time (minutes)
    /// </summary>
    public decimal? AvgCompletionTime { get; init; }

    /// <summary>
    /// Average rating received
    /// </summary>
    public decimal? AvgRating { get; init; }

    /// <summary>
    /// Efficiency score (requests per hour)
    /// </summary>
    public decimal? EfficiencyScore { get; init; }
}

