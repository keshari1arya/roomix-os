using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Housekeeping.Abstractions;
using RoomixOS.Application.Housekeeping.Interfaces;
using RoomixOS.Application.Housekeeping.Responses;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Domain.Housekeeping.Entities;
using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Application.Housekeeping.Services;

/// <summary>
/// Service for housekeeping analytics and reporting
/// </summary>
public sealed class HousekeepingAnalyticsService : IHousekeepingAnalyticsService
{
    private readonly IHousekeepingReadDbContext _readContext;
    private readonly IStatusTransitionService _statusTransitionService;
    private readonly IHotelsReadDbContext _hotelsReadContext;
    private readonly IAuthReadDbContext _authReadContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<HousekeepingAnalyticsService> _logger;

    public HousekeepingAnalyticsService(
        IHousekeepingReadDbContext readContext,
        IStatusTransitionService statusTransitionService,
        IHotelsReadDbContext hotelsReadContext,
        IAuthReadDbContext authReadContext,
        ICurrentUserContext currentUserContext,
        ILogger<HousekeepingAnalyticsService> logger)
    {
        _readContext = readContext ?? throw new ArgumentNullException(nameof(readContext));
        _statusTransitionService = statusTransitionService ?? throw new ArgumentNullException(nameof(statusTransitionService));
        _hotelsReadContext = hotelsReadContext ?? throw new ArgumentNullException(nameof(hotelsReadContext));
        _authReadContext = authReadContext ?? throw new ArgumentNullException(nameof(authReadContext));
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<RequestPerformanceMetricsResponse>> GetRequestMetricsAsync(
        Guid requestId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting performance metrics for request {RequestId}", requestId);

        var tenantId = _currentUserContext.TenantId;

        var request = await _readContext.HousekeepingRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.TenantId == tenantId, ct);

        if (request == null)
        {
            return Result<RequestPerformanceMetricsResponse>.NotFound("Housekeeping request not found");
        }

        // Calculate average times for comparison
        var dateFrom = DateTime.SpecifyKind(request.RequestedUtc.Date, DateTimeKind.Utc);
        var dateTo = dateFrom.AddDays(30); // Last 30 days for comparison

        var avgMetrics = await CalculateAverageMetricsAsync(request.HotelId, dateFrom, dateTo, ct);

        var response = new RequestPerformanceMetricsResponse
        {
            RequestId = requestId,
            TimeToAssignMinutes = request.TimeToAssignMinutes,
            TimeToStartMinutes = request.TimeToStartMinutes,
            TimeToCompleteMinutes = request.TimeToCompleteMinutes,
            TotalCycleTimeMinutes = request.TotalCycleTimeMinutes,
            ComparisonToAverage = new PerformanceComparison
            {
                TimeToAssignDifference = request.TimeToAssignMinutes.HasValue && avgMetrics.AvgTimeToAssign.HasValue
                    ? request.TimeToAssignMinutes.Value - (int)avgMetrics.AvgTimeToAssign.Value
                    : null,
                TimeToStartDifference = request.TimeToStartMinutes.HasValue && avgMetrics.AvgTimeToStart.HasValue
                    ? request.TimeToStartMinutes.Value - (int)avgMetrics.AvgTimeToStart.Value
                    : null,
                TimeToCompleteDifference = request.TimeToCompleteMinutes.HasValue && avgMetrics.AvgTimeToComplete.HasValue
                    ? request.TimeToCompleteMinutes.Value - (int)avgMetrics.AvgTimeToComplete.Value
                    : null,
                TotalCycleTimeDifference = request.TotalCycleTimeMinutes.HasValue && avgMetrics.AvgTotalCycleTime.HasValue
                    ? request.TotalCycleTimeMinutes.Value - (int)avgMetrics.AvgTotalCycleTime.Value
                    : null
            }
        };

        return Result<RequestPerformanceMetricsResponse>.Success(response);
    }

    public async Task<Result<DailyAnalyticsResponse>> GetDailyAnalyticsAsync(
        Guid hotelId,
        DateOnly date,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting daily analytics for hotel {HotelId} on {Date}", hotelId, date);

        var tenantId = _currentUserContext.TenantId;
        var dateFrom = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dateTo = date.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        var requests = await _readContext.HousekeepingRequests
            .Where(r => r.TenantId == tenantId
                && r.HotelId == hotelId
                && r.RequestedUtc >= dateFrom
                && r.RequestedUtc <= dateTo)
            .ToListAsync(ct);

        var completedRequests = requests.Where(r => r.Status == RequestStatus.Completed).ToList();
        var cancelledRequests = requests.Where(r => r.Status == RequestStatus.Cancelled).ToList();
        var escalatedRequests = requests.Where(r => r.Status == RequestStatus.Escalated).ToList();

        // Calculate averages
        var avgTimeToAssign = completedRequests
            .Where(r => r.TimeToAssignMinutes.HasValue)
            .Select(r => (decimal)r.TimeToAssignMinutes!.Value)
            .DefaultIfEmpty(0)
            .Average();

        var avgTimeToStart = completedRequests
            .Where(r => r.TimeToStartMinutes.HasValue)
            .Select(r => (decimal)r.TimeToStartMinutes!.Value)
            .DefaultIfEmpty(0)
            .Average();

        var avgTimeToComplete = completedRequests
            .Where(r => r.TimeToCompleteMinutes.HasValue)
            .Select(r => (decimal)r.TimeToCompleteMinutes!.Value)
            .DefaultIfEmpty(0)
            .Average();

        var avgTotalCycleTime = completedRequests
            .Where(r => r.TotalCycleTimeMinutes.HasValue)
            .Select(r => (decimal)r.TotalCycleTimeMinutes!.Value)
            .DefaultIfEmpty(0)
            .Average();

        // Rating metrics
        var ratedRequests = requests.Where(r => r.Rating.HasValue).ToList();
        var avgRating = ratedRequests.Any()
            ? (decimal?)ratedRequests.Average(r => r.Rating!.Value)
            : null;

        var ratingDistribution = new Dictionary<int, int>
        {
            { 1, ratedRequests.Count(r => r.Rating == 1) },
            { 2, ratedRequests.Count(r => r.Rating == 2) },
            { 3, ratedRequests.Count(r => r.Rating == 3) },
            { 4, ratedRequests.Count(r => r.Rating == 4) },
            { 5, ratedRequests.Count(r => r.Rating == 5) }
        };

        // Bottleneck counts
        var stuckInPending = requests.Count(r => r.IsStuckInPending);
        var stuckInAssigned = requests.Count(r => r.IsStuckInAssigned);
        var stuckInProgress = requests.Count(r => r.IsStuckInProgress);

        var response = new DailyAnalyticsResponse
        {
            Date = date,
            HotelId = hotelId,
            TotalRequests = requests.Count,
            CompletedRequests = completedRequests.Count,
            CancelledRequests = cancelledRequests.Count,
            EscalatedRequests = escalatedRequests.Count,
            AvgTimeToAssign = avgTimeToAssign > 0 ? avgTimeToAssign : null,
            AvgTimeToStart = avgTimeToStart > 0 ? avgTimeToStart : null,
            AvgTimeToComplete = avgTimeToComplete > 0 ? avgTimeToComplete : null,
            AvgTotalCycleTime = avgTotalCycleTime > 0 ? avgTotalCycleTime : null,
            AvgRating = avgRating,
            TotalRatings = ratedRequests.Count,
            RatingDistribution = ratingDistribution,
            RequestsStuckInPending = stuckInPending,
            RequestsStuckInAssigned = stuckInAssigned,
            RequestsStuckInProgress = stuckInProgress
        };

        return Result<DailyAnalyticsResponse>.Success(response);
    }

    public async Task<Result<AnalyticsReportResponse>> GetAnalyticsReportAsync(
        Guid hotelId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting analytics report for hotel {HotelId} from {FromDate} to {ToDate}", hotelId, fromDate, toDate);

        var tenantId = _currentUserContext.TenantId;
        var dateFrom = fromDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dateTo = toDate.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        var requests = await _readContext.HousekeepingRequests
            .Where(r => r.TenantId == tenantId
                && r.HotelId == hotelId
                && r.RequestedUtc >= dateFrom
                && r.RequestedUtc <= dateTo)
            .ToListAsync(ct);

        // Calculate summary metrics
        var completedRequests = requests.Where(r => r.Status == RequestStatus.Completed).ToList();
        var ratedRequests = requests.Where(r => r.Rating.HasValue).ToList();

        var summary = new SummaryMetrics
        {
            TotalRequests = requests.Count,
            CompletedRequests = completedRequests.Count,
            CompletionRate = requests.Count > 0
                ? (decimal)completedRequests.Count / requests.Count * 100
                : 0,
            AvgTimeToAssign = completedRequests
                .Where(r => r.TimeToAssignMinutes.HasValue)
                .Select(r => (decimal)r.TimeToAssignMinutes!.Value)
                .DefaultIfEmpty(0)
                .Average(),
            AvgTimeToStart = completedRequests
                .Where(r => r.TimeToStartMinutes.HasValue)
                .Select(r => (decimal)r.TimeToStartMinutes!.Value)
                .DefaultIfEmpty(0)
                .Average(),
            AvgTimeToComplete = completedRequests
                .Where(r => r.TimeToCompleteMinutes.HasValue)
                .Select(r => (decimal)r.TimeToCompleteMinutes!.Value)
                .DefaultIfEmpty(0)
                .Average(),
            AvgTotalCycleTime = completedRequests
                .Where(r => r.TotalCycleTimeMinutes.HasValue)
                .Select(r => (decimal)r.TotalCycleTimeMinutes!.Value)
                .DefaultIfEmpty(0)
                .Average(),
            AvgRating = ratedRequests.Any()
                ? (decimal?)ratedRequests.Average(r => r.Rating!.Value)
                : null,
            TotalRatings = ratedRequests.Count
        };

        // Daily breakdown
        var dailyBreakdown = new List<DailyAnalyticsResponse>();
        var currentDate = fromDate;
        while (currentDate <= toDate)
        {
            var dailyResult = await GetDailyAnalyticsAsync(hotelId, currentDate, ct);
            if (dailyResult.IsSuccess && dailyResult.Value != null)
            {
                dailyBreakdown.Add(dailyResult.Value);
            }
            currentDate = currentDate.AddDays(1);
        }

        // Staff performance
        var staffPerformance = await CalculateStaffPerformanceAsync(hotelId, dateFrom, dateTo, ct);

        // Request type breakdown
        var cleaningRequests = requests.Where(r => r.RequestType == RequestType.Cleaning && r.Status == RequestStatus.Completed).ToList();
        var amenityRequests = requests.Where(r => r.RequestType == RequestType.Amenity && r.Status == RequestStatus.Completed).ToList();

        var requestTypeBreakdown = new RequestTypeBreakdown
        {
            Cleaning = new RequestTypeMetrics
            {
                Count = cleaningRequests.Count,
                AvgCompletionTime = cleaningRequests
                    .Where(r => r.TimeToCompleteMinutes.HasValue)
                    .Select(r => (decimal)r.TimeToCompleteMinutes!.Value)
                    .DefaultIfEmpty(0)
                    .Average(),
                AvgRating = cleaningRequests
                    .Where(r => r.Rating.HasValue)
                    .Select(r => (decimal)r.Rating!.Value)
                    .DefaultIfEmpty(0)
                    .Average()
            },
            Amenity = new RequestTypeMetrics
            {
                Count = amenityRequests.Count,
                AvgCompletionTime = amenityRequests
                    .Where(r => r.TimeToCompleteMinutes.HasValue)
                    .Select(r => (decimal)r.TimeToCompleteMinutes!.Value)
                    .DefaultIfEmpty(0)
                    .Average(),
                AvgRating = amenityRequests
                    .Where(r => r.Rating.HasValue)
                    .Select(r => (decimal)r.Rating!.Value)
                    .DefaultIfEmpty(0)
                    .Average()
            }
        };

        var response = new AnalyticsReportResponse
        {
            FromDate = fromDate,
            ToDate = toDate,
            HotelId = hotelId,
            Summary = summary,
            DailyBreakdown = dailyBreakdown,
            StaffPerformance = staffPerformance,
            RequestTypeBreakdown = requestTypeBreakdown
        };

        return Result<AnalyticsReportResponse>.Success(response);
    }

    public async Task<Result<IReadOnlyList<BottleneckAlertResponse>>> GetBottleneckAlertsAsync(
        Guid hotelId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Getting bottleneck alerts for hotel {HotelId}", hotelId);

        var tenantId = _currentUserContext.TenantId;
        var now = DateTime.UtcNow;

        var stuckRequests = await _readContext.HousekeepingRequests
            .Where(r => r.TenantId == tenantId
                && r.HotelId == hotelId
                && (r.IsStuckInPending || r.IsStuckInAssigned || r.IsStuckInProgress))
            .ToListAsync(ct);

        // Get room numbers
        var roomIds = stuckRequests.Select(r => r.RoomId).Distinct().ToList();
        var rooms = await _hotelsReadContext.Rooms
            .Where(room => roomIds.Contains(room.Id) && room.HotelId == hotelId)
            .ToDictionaryAsync(room => room.Id, room => room.Number, ct);

        var alerts = new List<BottleneckAlertResponse>();

        foreach (var request in stuckRequests)
        {
            int stuckDuration = 0;
            string severity = "Medium";
            var suggestedActions = new List<string>();

            if (request.IsStuckInPending)
            {
                stuckDuration = (int)(now - request.RequestedUtc).TotalMinutes;
                severity = "High";
                suggestedActions.Add("Assign to available staff");
                suggestedActions.Add("Escalate to supervisor");
            }
            else if (request.IsStuckInAssigned && request.AssignedAtUtc.HasValue)
            {
                stuckDuration = (int)(now - request.AssignedAtUtc.Value).TotalMinutes;
                severity = "Medium";
                suggestedActions.Add("Contact assigned staff");
                suggestedActions.Add("Reassign if needed");
            }
            else if (request.IsStuckInProgress && request.InProgressAtUtc.HasValue)
            {
                stuckDuration = (int)(now - request.InProgressAtUtc.Value).TotalMinutes;
                severity = "Medium";
                suggestedActions.Add("Check if staff needs assistance");
                suggestedActions.Add("Escalate if delayed");
            }

            alerts.Add(new BottleneckAlertResponse
            {
                RequestId = request.Id,
                RoomNumber = rooms.GetValueOrDefault(request.RoomId),
                Status = request.Status,
                StuckDurationMinutes = stuckDuration,
                Severity = severity,
                SuggestedActions = suggestedActions
            });
        }

        return Result<IReadOnlyList<BottleneckAlertResponse>>.Success(alerts.OrderByDescending(a => a.StuckDurationMinutes).ToList());
    }

    public async Task<Result<IReadOnlyList<StatusTransitionLogResponse>>> GetStatusHistoryAsync(
        Guid requestId,
        CancellationToken ct = default)
    {
        return await _statusTransitionService.GetStatusHistoryAsync(requestId, ct);
    }

    // ==================== Private Helper Methods ====================

    private async Task<(decimal? AvgTimeToAssign, decimal? AvgTimeToStart, decimal? AvgTimeToComplete, decimal? AvgTotalCycleTime)> CalculateAverageMetricsAsync(
        Guid hotelId,
        DateTime dateFrom,
        DateTime dateTo,
        CancellationToken ct)
    {
        var requests = await _readContext.HousekeepingRequests
            .Where(r => r.TenantId == _currentUserContext.TenantId
                && r.HotelId == hotelId
                && r.Status == RequestStatus.Completed
                && r.RequestedUtc >= dateFrom
                && r.RequestedUtc <= dateTo)
            .ToListAsync(ct);

        var avgTimeToAssign = requests
            .Where(r => r.TimeToAssignMinutes.HasValue)
            .Select(r => (decimal)r.TimeToAssignMinutes!.Value)
            .DefaultIfEmpty(0)
            .Average();

        var avgTimeToStart = requests
            .Where(r => r.TimeToStartMinutes.HasValue)
            .Select(r => (decimal)r.TimeToStartMinutes!.Value)
            .DefaultIfEmpty(0)
            .Average();

        var avgTimeToComplete = requests
            .Where(r => r.TimeToCompleteMinutes.HasValue)
            .Select(r => (decimal)r.TimeToCompleteMinutes!.Value)
            .DefaultIfEmpty(0)
            .Average();

        var avgTotalCycleTime = requests
            .Where(r => r.TotalCycleTimeMinutes.HasValue)
            .Select(r => (decimal)r.TotalCycleTimeMinutes!.Value)
            .DefaultIfEmpty(0)
            .Average();

        return (
            avgTimeToAssign > 0 ? avgTimeToAssign : null,
            avgTimeToStart > 0 ? avgTimeToStart : null,
            avgTimeToComplete > 0 ? avgTimeToComplete : null,
            avgTotalCycleTime > 0 ? avgTotalCycleTime : null
        );
    }

    private async Task<List<StaffPerformanceMetrics>> CalculateStaffPerformanceAsync(
        Guid hotelId,
        DateTime dateFrom,
        DateTime dateTo,
        CancellationToken ct)
    {
        var requests = await _readContext.HousekeepingRequests
            .Where(r => r.TenantId == _currentUserContext.TenantId
                && r.HotelId == hotelId
                && r.Status == RequestStatus.Completed
                && r.AssignedToUserId.HasValue
                && r.CompletedAtUtc >= dateFrom
                && r.CompletedAtUtc <= dateTo)
            .ToListAsync(ct);

        var staffGroups = requests
            .Where(r => r.AssignedToUserId.HasValue)
            .GroupBy(r => r.AssignedToUserId!.Value)
            .ToList();

        var staffUserIds = staffGroups.Select(g => g.Key).ToList();
        var users = await _authReadContext.Users
            .Where(u => staffUserIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => $"{u.FirstName} {u.LastName}".Trim(), ct);

        var staffMetrics = new List<StaffPerformanceMetrics>();

        foreach (var group in staffGroups)
        {
            var staffRequests = group.ToList();
            var completedRequests = staffRequests.Where(r => r.TimeToCompleteMinutes.HasValue).ToList();
            var ratedRequests = staffRequests.Where(r => r.Rating.HasValue).ToList();

            // Calculate efficiency: requests per hour (assuming 8 hour work day)
            var totalHours = (dateTo - dateFrom).TotalHours;
            var efficiencyScore = totalHours > 0
                ? (decimal)(staffRequests.Count / totalHours)
                : 0;

            staffMetrics.Add(new StaffPerformanceMetrics
            {
                StaffUserId = group.Key,
                StaffName = users.GetValueOrDefault(group.Key, "Unknown"),
                RequestsCompleted = staffRequests.Count,
                AvgCompletionTime = completedRequests.Any()
                    ? (decimal?)completedRequests.Average(r => r.TimeToCompleteMinutes!.Value)
                    : null,
                AvgRating = ratedRequests.Any()
                    ? (decimal?)ratedRequests.Average(r => r.Rating!.Value)
                    : null,
                EfficiencyScore = efficiencyScore
            });
        }

        return staffMetrics.OrderByDescending(m => m.RequestsCompleted).ToList();
    }
}

