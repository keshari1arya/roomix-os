using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Housekeeping.Abstractions;
using RoomixOS.Application.Housekeeping.Interfaces;
using RoomixOS.Application.Housekeeping.Responses;
using RoomixOS.Domain.Housekeeping.Entities;
using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Application.Housekeeping.Services;

/// <summary>
/// Service for logging status transitions and detecting bottlenecks
/// </summary>
public sealed class StatusTransitionService : IStatusTransitionService
{
    private readonly IHousekeepingWriteDbContext _writeContext;
    private readonly IHousekeepingReadDbContext _readContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly ILogger<StatusTransitionService> _logger;

    public StatusTransitionService(
        IHousekeepingWriteDbContext writeContext,
        IHousekeepingReadDbContext readContext,
        ICurrentUserContext currentUserContext,
        ILogger<StatusTransitionService> logger)
    {
        _writeContext = writeContext ?? throw new ArgumentNullException(nameof(writeContext));
        _readContext = readContext ?? throw new ArgumentNullException(nameof(readContext));
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result> LogStatusTransitionAsync(
        Guid requestId,
        RequestStatus? previousStatus,
        RequestStatus newStatus,
        Guid changedByUserId,
        string? notes = null,
        CancellationToken ct = default)
    {
        _logger.LogInformation(
            "Logging status transition for request {RequestId}: {PreviousStatus} -> {NewStatus}",
            requestId, previousStatus, newStatus);

        var tenantId = _currentUserContext.TenantId;
        var now = DateTime.UtcNow;

        // Get the request
        var request = await _writeContext.HousekeepingRequests
            .FirstOrDefaultAsync(r => r.Id == requestId && r.TenantId == tenantId, ct);

        if (request == null)
        {
            return Result.NotFound("Housekeeping request not found");
        }

        // Calculate duration in previous status
        int? durationInPreviousStatus = null;
        if (previousStatus != null)
        {
            // Get the timestamp when previous status was set
            DateTime? previousStatusTimestamp = previousStatus switch
            {
                RequestStatus.Pending => request.RequestedUtc,
                RequestStatus.Assigned => request.AssignedAtUtc,
                RequestStatus.InProgress => request.InProgressAtUtc,
                RequestStatus.Escalated => request.EscalatedAtUtc,
                _ => null
            };

            if (previousStatusTimestamp.HasValue)
            {
                durationInPreviousStatus = (int)(now - previousStatusTimestamp.Value).TotalMinutes;
            }
        }

        // Create status log entry
        var statusLog = new HousekeepingRequestStatusLog
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            HousekeepingRequestId = requestId,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            ChangedByUserId = changedByUserId,
            ChangedAtUtc = now,
            Notes = notes,
            DurationInPreviousStatusMinutes = durationInPreviousStatus,
            CreatedAt = now,
            CreatedBy = changedByUserId
        };

        _writeContext.StatusLogs.Add(statusLog);

        // Update request timestamps based on new status
        request.StatusChangedByUserId = changedByUserId;
        request.LastStatusChangeUtc = now;

        switch (newStatus)
        {
            case RequestStatus.Assigned:
                if (!request.AssignedAtUtc.HasValue)
                {
                    request.AssignedAtUtc = now;
                    request.TimeToAssignMinutes = (int)(now - request.RequestedUtc).TotalMinutes;
                }
                break;

            case RequestStatus.InProgress:
                if (!request.InProgressAtUtc.HasValue)
                {
                    request.InProgressAtUtc = now;
                    if (request.AssignedAtUtc.HasValue)
                    {
                        request.TimeToStartMinutes = (int)(now - request.AssignedAtUtc.Value).TotalMinutes;
                    }
                }
                break;

            case RequestStatus.Completed:
                if (!request.CompletedAtUtc.HasValue)
                {
                    request.CompletedAtUtc = now;
                    if (request.InProgressAtUtc.HasValue)
                    {
                        request.TimeToCompleteMinutes = (int)(now - request.InProgressAtUtc.Value).TotalMinutes;
                    }
                    request.TotalCycleTimeMinutes = (int)(now - request.RequestedUtc).TotalMinutes;
                    request.ActualDurationMinutes = request.TimeToCompleteMinutes;
                }
                break;

            case RequestStatus.Escalated:
                if (!request.EscalatedAtUtc.HasValue)
                {
                    request.EscalatedAtUtc = now;
                }
                break;
        }

        // Reset bottleneck flags when status changes
        request.IsStuckInPending = false;
        request.IsStuckInAssigned = false;
        request.IsStuckInProgress = false;

        await _writeContext.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Status transition logged successfully for request {RequestId}",
            requestId);

        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<StatusTransitionLogResponse>>> GetStatusHistoryAsync(
        Guid requestId,
        CancellationToken ct = default)
    {
        var tenantId = _currentUserContext.TenantId;

        var logs = await _readContext.StatusLogs
            .Where(log => log.HousekeepingRequestId == requestId && log.TenantId == tenantId)
            .OrderBy(log => log.ChangedAtUtc)
            .ToListAsync(ct);

        // For now, we'll leave ChangedByUserName as null since we don't have direct access to Users
        // This can be populated by the calling service or mapper if needed
        var response = logs.Select(log => new StatusTransitionLogResponse
        {
            PreviousStatus = log.PreviousStatus,
            NewStatus = log.NewStatus,
            ChangedByUserId = log.ChangedByUserId,
            ChangedByUserName = null, // Can be populated by mapper if user context is available
            ChangedAtUtc = log.ChangedAtUtc,
            Notes = log.Notes,
            DurationInPreviousStatusMinutes = log.DurationInPreviousStatusMinutes
        }).ToList();

        return Result<IReadOnlyList<StatusTransitionLogResponse>>.Success(response);
    }

    public async Task<Result> DetectAndFlagBottlenecksAsync(
        Guid hotelId,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Detecting bottlenecks for hotel {HotelId}", hotelId);

        var tenantId = _currentUserContext.TenantId;
        var now = DateTime.UtcNow;

        // Default thresholds (can be made configurable per hotel)
        const int pendingThresholdMinutes = 15;
        const int assignedThresholdMinutes = 30;
        const decimal inProgressBufferPercent = 0.5m;

        // Detect stuck in Pending
        var stuckInPending = await _writeContext.HousekeepingRequests
            .Where(r => r.TenantId == tenantId
                && r.HotelId == hotelId
                && r.Status == RequestStatus.Pending
                && !r.IsStuckInPending
                && (now - r.RequestedUtc).TotalMinutes > pendingThresholdMinutes)
            .ToListAsync(ct);

        foreach (var request in stuckInPending)
        {
            request.IsStuckInPending = true;
            _logger.LogWarning(
                "Request {RequestId} stuck in Pending for {Minutes} minutes",
                request.Id, (int)(now - request.RequestedUtc).TotalMinutes);
        }

        // Detect stuck in Assigned
        var stuckInAssigned = await _writeContext.HousekeepingRequests
            .Where(r => r.TenantId == tenantId
                && r.HotelId == hotelId
                && r.Status == RequestStatus.Assigned
                && !r.IsStuckInAssigned
                && r.AssignedAtUtc.HasValue
                && (now - r.AssignedAtUtc.Value).TotalMinutes > assignedThresholdMinutes)
            .ToListAsync(ct);

        foreach (var request in stuckInAssigned)
        {
            request.IsStuckInAssigned = true;
            _logger.LogWarning(
                "Request {RequestId} stuck in Assigned for {Minutes} minutes",
                request.Id, (int)(now - request.AssignedAtUtc!.Value).TotalMinutes);
        }

        // Detect stuck in Progress
        var stuckInProgress = await _writeContext.HousekeepingRequests
            .Where(r => r.TenantId == tenantId
                && r.HotelId == hotelId
                && r.Status == RequestStatus.InProgress
                && !r.IsStuckInProgress
                && r.InProgressAtUtc.HasValue
                && r.EstimatedDurationMinutes > 0)
            .ToListAsync(ct)
            .ContinueWith(task => task.Result.Where(r =>
            {
                var threshold = r.EstimatedDurationMinutes * (1 + (double)inProgressBufferPercent);
                return (now - r.InProgressAtUtc!.Value).TotalMinutes > threshold;
            }).ToList(), ct);

        foreach (var request in stuckInProgress)
        {
            request.IsStuckInProgress = true;
            _logger.LogWarning(
                "Request {RequestId} stuck in Progress for {Minutes} minutes (estimated: {Estimated} min)",
                request.Id,
                (int)(now - request.InProgressAtUtc!.Value).TotalMinutes,
                request.EstimatedDurationMinutes);
        }

        if (stuckInPending.Count > 0 || stuckInAssigned.Count > 0 || stuckInProgress.Count > 0)
        {
            await _writeContext.SaveChangesAsync(ct);
            _logger.LogInformation(
                "Flagged {PendingCount} stuck in Pending, {AssignedCount} stuck in Assigned, {ProgressCount} stuck in Progress",
                stuckInPending.Count, stuckInAssigned.Count, stuckInProgress.Count);
        }

        return Result.Success();
    }
}

