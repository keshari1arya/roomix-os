namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Summary metrics for a date range
/// </summary>
public sealed class SummaryMetrics
{
    /// <summary>
    /// Total requests in the period
    /// </summary>
    public int TotalRequests { get; init; }

    /// <summary>
    /// Completed requests
    /// </summary>
    public int CompletedRequests { get; init; }

    /// <summary>
    /// Completion rate (percentage)
    /// </summary>
    public decimal CompletionRate { get; init; }

    /// <summary>
    /// Average time to assign (minutes)
    /// </summary>
    public decimal? AvgTimeToAssign { get; init; }

    /// <summary>
    /// Average time to start (minutes)
    /// </summary>
    public decimal? AvgTimeToStart { get; init; }

    /// <summary>
    /// Average time to complete (minutes)
    /// </summary>
    public decimal? AvgTimeToComplete { get; init; }

    /// <summary>
    /// Average total cycle time (minutes)
    /// </summary>
    public decimal? AvgTotalCycleTime { get; init; }

    /// <summary>
    /// Average rating
    /// </summary>
    public decimal? AvgRating { get; init; }

    /// <summary>
    /// Total ratings received
    /// </summary>
    public int TotalRatings { get; init; }
}

