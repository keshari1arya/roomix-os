using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Response DTO for status transition log entries
/// </summary>
public sealed class StatusTransitionLogResponse
{
    /// <summary>
    /// Previous status (null for initial creation)
    /// </summary>
    public RequestStatus? PreviousStatus { get; init; }

    /// <summary>
    /// New status after transition
    /// </summary>
    public RequestStatus NewStatus { get; init; }

    /// <summary>
    /// User who changed the status
    /// </summary>
    public Guid ChangedByUserId { get; init; }

    /// <summary>
    /// Name of the user who changed the status
    /// </summary>
    public string? ChangedByUserName { get; init; }

    /// <summary>
    /// When the status change occurred
    /// </summary>
    public DateTime ChangedAtUtc { get; init; }

    /// <summary>
    /// Optional notes/reason for the status change
    /// </summary>
    public string? Notes { get; init; }

    /// <summary>
    /// Duration spent in the previous status (in minutes)
    /// </summary>
    public int? DurationInPreviousStatusMinutes { get; init; }
}

