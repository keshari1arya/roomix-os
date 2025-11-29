using RoomixOS.Domain.Laundry.Enums;

namespace RoomixOS.Application.Laundry.Response;

/// <summary>
/// Response DTO for a processing log entry
/// </summary>
public sealed class ProcessingLogResponse
{
    public Guid Id { get; set; }
    public Guid LaundryRequestId { get; set; }
    public ProcessingStage Stage { get; set; }
    public Guid? ProcessedBy { get; set; }
    public string? ProcessedByName { get; set; }
    public DateTime ProcessedAt { get; set; }
    public string? Notes { get; set; }
}

