using RoomixOS.Domain.Common;
using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Domain.Housekeeping.Entities;

/// <summary>
/// Logs every status transition for housekeeping requests
/// Provides complete audit trail and enables analytics
/// </summary>
public class HousekeepingRequestStatusLog : BaseTenantEntity
{
    /// <summary>
    /// Reference to the housekeeping request
    /// </summary>
    public Guid HousekeepingRequestId { get; set; }

    /// <summary>
    /// Previous status (null for initial creation)
    /// </summary>
    public RequestStatus? PreviousStatus { get; set; }

    /// <summary>
    /// New status after transition
    /// </summary>
    public RequestStatus NewStatus { get; set; }

    /// <summary>
    /// User who changed the status
    /// </summary>
    public Guid ChangedByUserId { get; set; }

    /// <summary>
    /// When the status change occurred
    /// </summary>
    public DateTime ChangedAtUtc { get; set; }

    /// <summary>
    /// Optional notes/reason for the status change
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Duration spent in the previous status (in minutes)
    /// Calculated as: ChangedAtUtc - PreviousStatusChangedAtUtc
    /// </summary>
    public int? DurationInPreviousStatusMinutes { get; set; }
}

