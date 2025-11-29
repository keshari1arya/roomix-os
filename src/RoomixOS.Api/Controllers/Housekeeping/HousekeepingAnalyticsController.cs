using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Housekeeping.Interfaces;
using RoomixOS.Application.Housekeeping.Responses;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Housekeeping;

/// <summary>
/// Controller for housekeeping analytics and reporting
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/housekeeping/admin/analytics")]
[Authorize(Policy = "HousekeepingServices")]
[Produces("application/json")]
public sealed class HousekeepingAnalyticsController : ControllerBase
{
    private readonly IHousekeepingAnalyticsService _analyticsService;
    private readonly ILogger<HousekeepingAnalyticsController> _logger;

    public HousekeepingAnalyticsController(
        IHousekeepingAnalyticsService analyticsService,
        ILogger<HousekeepingAnalyticsController> logger)
    {
        _analyticsService = analyticsService ?? throw new ArgumentNullException(nameof(analyticsService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get daily analytics for a specific date
    /// </summary>
    [HttpGet("daily")]
    [RequirePermission("Housekeeping", "View")]
    [ProducesResponseType(typeof(DailyAnalyticsResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult<DailyAnalyticsResponse>> GetDailyAnalytics(
        [FromRoute] Guid hotelId,
        [FromQuery] string? date = null,
        CancellationToken cancellationToken = default)
    {
        var targetDate = date != null && DateOnly.TryParse(date, out var parsedDate)
            ? parsedDate
            : DateOnly.FromDateTime(DateTime.UtcNow);

        _logger.LogInformation("Getting daily analytics for hotel {HotelId} on {Date}", hotelId, targetDate);

        var result = await _analyticsService.GetDailyAnalyticsAsync(hotelId, targetDate, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get analytics report for a date range
    /// </summary>
    [HttpGet("report")]
    [RequirePermission("Housekeeping", "View")]
    [ProducesResponseType(typeof(AnalyticsReportResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult<AnalyticsReportResponse>> GetAnalyticsReport(
        [FromRoute] Guid hotelId,
        [FromQuery] string? fromDate = null,
        [FromQuery] string? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var from = fromDate != null && DateOnly.TryParse(fromDate, out var parsedFrom)
            ? parsedFrom
            : DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-30));

        var to = toDate != null && DateOnly.TryParse(toDate, out var parsedTo)
            ? parsedTo
            : DateOnly.FromDateTime(DateTime.UtcNow);

        if (from > to)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid date range",
                Detail = "From date must be before or equal to To date"
            });
        }

        _logger.LogInformation("Getting analytics report for hotel {HotelId} from {FromDate} to {ToDate}", hotelId, from, to);

        var result = await _analyticsService.GetAnalyticsReportAsync(hotelId, from, to, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get current bottleneck alerts
    /// </summary>
    [HttpGet("bottlenecks")]
    [RequirePermission("Housekeeping", "View")]
    [ProducesResponseType(typeof(IReadOnlyList<BottleneckAlertResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IReadOnlyList<BottleneckAlertResponse>>> GetBottleneckAlerts(
        [FromRoute] Guid hotelId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting bottleneck alerts for hotel {HotelId}", hotelId);

        var result = await _analyticsService.GetBottleneckAlertsAsync(hotelId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get status history for a specific request
    /// </summary>
    [HttpGet("requests/{requestId:guid}/history")]
    [RequirePermission("Housekeeping", "View")]
    [ProducesResponseType(typeof(IReadOnlyList<StatusTransitionLogResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<IReadOnlyList<StatusTransitionLogResponse>>> GetStatusHistory(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting status history for request {RequestId}", requestId);

        var result = await _analyticsService.GetStatusHistoryAsync(requestId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get performance metrics for a specific request
    /// </summary>
    [HttpGet("requests/{requestId:guid}/metrics")]
    [RequirePermission("Housekeeping", "View")]
    [ProducesResponseType(typeof(RequestPerformanceMetricsResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<RequestPerformanceMetricsResponse>> GetRequestMetrics(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting performance metrics for request {RequestId}", requestId);

        var result = await _analyticsService.GetRequestMetricsAsync(requestId, cancellationToken);

        return result.ToActionResult();
    }
}

