using RoomixOS.Domain.Common;
using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Domain.Housekeeping.Entities;

/// <summary>
/// Specific cleaning task details and preferences
/// </summary>
public class CleaningTask : BaseTenantEntity
{

    /// <summary>
    /// Reference to the base housekeeping request
    /// </summary>
    public Guid HousekeepingRequestId { get; set; }
    public HousekeepingRequest? HousekeepingRequest { get; set; }

    public Guid RoomId { get; set; }
    public CleaningType CleaningType { get; set; }

    /// <summary>
    /// Special cleaning requests from guest
    /// Example: "Eco-friendly products, Quiet hours, Extra towels"
    /// </summary>
    public string? SpecialRequests { get; set; }

    /// <summary>
    /// Whether quality check was performed
    /// </summary>
    public bool QualityCheck { get; set; }

    /// <summary>
    /// User who performed quality check
    /// </summary>
    public Guid? QualityCheckedBy { get; set; }
    public DateTime? QualityCheckedAt { get; set; }

    /// <summary>
    /// Any issues found during quality check
    /// </summary>
    public string? IssuesFound { get; set; }
}

