using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Response DTO for bottleneck alerts
/// </summary>
public sealed class BottleneckAlertResponse
{
    /// <summary>
    /// Request ID that is stuck
    /// </summary>
    public Guid RequestId { get; init; }

    /// <summary>
    /// Room number for the request
    /// </summary>
    public string? RoomNumber { get; init; }

    /// <summary>
    /// Current status where the request is stuck
    /// </summary>
    public RequestStatus Status { get; init; }

    /// <summary>
    /// How long the request has been stuck (in minutes)
    /// </summary>
    public int StuckDurationMinutes { get; init; }

    /// <summary>
    /// Severity level: High (Pending), Medium (Assigned/Progress)
    /// </summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>
    /// Suggested actions to resolve the bottleneck
    /// </summary>
    public List<string> SuggestedActions { get; init; } = new();
}

