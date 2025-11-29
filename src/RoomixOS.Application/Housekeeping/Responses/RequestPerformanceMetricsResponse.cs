namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Performance metrics for a specific housekeeping request
/// </summary>
public sealed class RequestPerformanceMetricsResponse
{
    /// <summary>
    /// Request ID
    /// </summary>
    public Guid RequestId { get; init; }

    /// <summary>
    /// Time from Requested to Assigned (in minutes)
    /// </summary>
    public int? TimeToAssignMinutes { get; init; }

    /// <summary>
    /// Time from Assigned to InProgress (in minutes)
    /// </summary>
    public int? TimeToStartMinutes { get; init; }

    /// <summary>
    /// Time from InProgress to Completed (in minutes)
    /// </summary>
    public int? TimeToCompleteMinutes { get; init; }

    /// <summary>
    /// Total time from Requested to Completed (in minutes)
    /// </summary>
    public int? TotalCycleTimeMinutes { get; init; }

    /// <summary>
    /// Comparison to average times (positive = slower, negative = faster)
    /// </summary>
    public PerformanceComparison? ComparisonToAverage { get; init; }
}

