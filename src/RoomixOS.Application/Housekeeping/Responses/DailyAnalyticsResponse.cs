namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Daily analytics for housekeeping operations
/// </summary>
public sealed class DailyAnalyticsResponse
{
    /// <summary>
    /// Date for which analytics are calculated
    /// </summary>
    public DateOnly Date { get; init; }

    /// <summary>
    /// Hotel ID
    /// </summary>
    public Guid HotelId { get; init; }

    // ==================== Request Counts ====================

    /// <summary>
    /// Total requests created on this date
    /// </summary>
    public int TotalRequests { get; init; }

    /// <summary>
    /// Requests completed on this date
    /// </summary>
    public int CompletedRequests { get; init; }

    /// <summary>
    /// Requests cancelled on this date
    /// </summary>
    public int CancelledRequests { get; init; }

    /// <summary>
    /// Requests escalated on this date
    /// </summary>
    public int EscalatedRequests { get; init; }

    // ==================== Average Times (minutes) ====================

    /// <summary>
    /// Average time to assign requests
    /// </summary>
    public decimal? AvgTimeToAssign { get; init; }

    /// <summary>
    /// Average time to start requests
    /// </summary>
    public decimal? AvgTimeToStart { get; init; }

    /// <summary>
    /// Average time to complete requests
    /// </summary>
    public decimal? AvgTimeToComplete { get; init; }

    /// <summary>
    /// Average total cycle time
    /// </summary>
    public decimal? AvgTotalCycleTime { get; init; }

    // ==================== Rating Metrics ====================

    /// <summary>
    /// Average rating (1.00 to 5.00)
    /// </summary>
    public decimal? AvgRating { get; init; }

    /// <summary>
    /// Total number of ratings received
    /// </summary>
    public int TotalRatings { get; init; }

    /// <summary>
    /// Rating distribution: {1: count, 2: count, 3: count, 4: count, 5: count}
    /// </summary>
    public Dictionary<int, int> RatingDistribution { get; init; } = new();

    // ==================== Bottleneck Metrics ====================

    /// <summary>
    /// Number of requests stuck in Pending status
    /// </summary>
    public int RequestsStuckInPending { get; init; }

    /// <summary>
    /// Number of requests stuck in Assigned status
    /// </summary>
    public int RequestsStuckInAssigned { get; init; }

    /// <summary>
    /// Number of requests stuck in InProgress status
    /// </summary>
    public int RequestsStuckInProgress { get; init; }
}

