using RoomixOS.Application.Common;
using RoomixOS.Application.Housekeeping.Responses;

namespace RoomixOS.Application.Housekeeping.Interfaces;

/// <summary>
/// Service for housekeeping analytics and reporting
/// </summary>
public interface IHousekeepingAnalyticsService
{
    /// <summary>
    /// Gets performance metrics for a specific request
    /// </summary>
    Task<Result<RequestPerformanceMetricsResponse>> GetRequestMetricsAsync(
        Guid requestId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets daily analytics for a specific date
    /// </summary>
    Task<Result<DailyAnalyticsResponse>> GetDailyAnalyticsAsync(
        Guid hotelId,
        DateOnly date,
        CancellationToken ct = default);

    /// <summary>
    /// Gets analytics report for a date range
    /// </summary>
    Task<Result<AnalyticsReportResponse>> GetAnalyticsReportAsync(
        Guid hotelId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken ct = default);

    /// <summary>
    /// Gets current bottleneck alerts for a hotel
    /// </summary>
    Task<Result<IReadOnlyList<BottleneckAlertResponse>>> GetBottleneckAlertsAsync(
        Guid hotelId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets status history for a request (delegates to IStatusTransitionService)
    /// </summary>
    Task<Result<IReadOnlyList<StatusTransitionLogResponse>>> GetStatusHistoryAsync(
        Guid requestId,
        CancellationToken ct = default);
}

