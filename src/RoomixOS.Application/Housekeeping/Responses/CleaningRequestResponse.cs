using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Application.Housekeeping.Responses;

/// <summary>
/// Detailed response for cleaning requests
/// </summary>
public class CleaningRequestResponse : HousekeepingRequestResponse
{
    public Guid CleaningTaskId { get; set; }
    public CleaningType CleaningType { get; set; }
    public string? SpecialRequests { get; set; }
    public bool QualityCheck { get; set; }
    public Guid? QualityCheckedBy { get; set; }
    public DateTime? QualityCheckedAt { get; set; }
    public string? IssuesFound { get; set; }
}

