using RoomixOS.Domain.Common;
using RoomixOS.Domain.Laundry.Enums;

namespace RoomixOS.Domain.Laundry.Entities;

/// <summary>
/// Audit trail for laundry processing stages
/// </summary>
public class LaundryProcessingLog : BaseTenantEntity
{
    /// <summary>
    /// Reference to the laundry request
    /// </summary>
    public Guid LaundryRequestId { get; set; }

    /// <summary>
    /// Processing stage that was completed
    /// </summary>
    public ProcessingStage Stage { get; set; }

    /// <summary>
    /// Staff member who processed this stage
    /// </summary>
    public Guid? ProcessedBy { get; set; }

    /// <summary>
    /// When this stage was processed
    /// </summary>
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Notes about this processing stage
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Navigation property to parent request
    /// </summary>
    public virtual LaundryRequest? LaundryRequest { get; set; }
}

