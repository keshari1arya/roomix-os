using RoomixOS.Application.Common;
using RoomixOS.Application.Housekeeping.Responses;
using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Application.Housekeeping.Interfaces;

/// <summary>
/// Service for logging status transitions and detecting bottlenecks
/// </summary>
public interface IStatusTransitionService
{
    /// <summary>
    /// Logs a status transition for a housekeeping request
    /// Updates timestamps and calculates duration metrics
    /// </summary>
    Task<Result> LogStatusTransitionAsync(
        Guid requestId,
        RequestStatus? previousStatus,
        RequestStatus newStatus,
        Guid changedByUserId,
        string? notes = null,
        CancellationToken ct = default);

    /// <summary>
    /// Gets the complete status history for a request
    /// </summary>
    Task<Result<IReadOnlyList<StatusTransitionLogResponse>>> GetStatusHistoryAsync(
        Guid requestId,
        CancellationToken ct = default);

    /// <summary>
    /// Detects and flags requests that are stuck in a status beyond threshold
    /// </summary>
    Task<Result> DetectAndFlagBottlenecksAsync(
        Guid hotelId,
        CancellationToken ct = default);
}

