namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Comparison metrics to average performance
/// </summary>
public sealed class PerformanceComparison
{
    /// <summary>
    /// Difference in TimeToAssign compared to average (minutes)
    /// </summary>
    public decimal? TimeToAssignDifference { get; init; }

    /// <summary>
    /// Difference in TimeToStart compared to average (minutes)
    /// </summary>
    public decimal? TimeToStartDifference { get; init; }

    /// <summary>
    /// Difference in TimeToComplete compared to average (minutes)
    /// </summary>
    public decimal? TimeToCompleteDifference { get; init; }

    /// <summary>
    /// Difference in TotalCycleTime compared to average (minutes)
    /// </summary>
    public decimal? TotalCycleTimeDifference { get; init; }
}

