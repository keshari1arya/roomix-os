namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Analytics report for a date range
/// </summary>
public sealed class AnalyticsReportResponse
{
    /// <summary>
    /// Start date of the report
    /// </summary>
    public DateOnly FromDate { get; init; }

    /// <summary>
    /// End date of the report
    /// </summary>
    public DateOnly ToDate { get; init; }

    /// <summary>
    /// Hotel ID
    /// </summary>
    public Guid HotelId { get; init; }

    /// <summary>
    /// Summary metrics across the entire date range
    /// </summary>
    public SummaryMetrics Summary { get; init; } = new();

    /// <summary>
    /// Daily breakdown of metrics
    /// </summary>
    public List<DailyAnalyticsResponse> DailyBreakdown { get; init; } = new();

    /// <summary>
    /// Staff performance metrics
    /// </summary>
    public List<StaffPerformanceMetrics> StaffPerformance { get; init; } = new();

    /// <summary>
    /// Request type breakdown
    /// </summary>
    public RequestTypeBreakdown RequestTypeBreakdown { get; init; } = new();
}
