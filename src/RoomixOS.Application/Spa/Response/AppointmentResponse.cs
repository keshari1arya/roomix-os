using RoomixOS.Domain.Spa.Enums;

namespace RoomixOS.Application.Spa.Response;

public sealed record AppointmentResponse
{
    public Guid Id { get; init; }
    public Guid TreatmentId { get; init; }
    public Guid? TherapistId { get; init; }
    public Guid? RoomId { get; init; }
    public DateTime StartUtc { get; init; }
    public DateTime EndUtc { get; init; }
    public int SessionDurationMinutes { get; init; }
    public AppointmentStatus Status { get; init; }
    public string? CustomizationNotes { get; init; }
    public int? Rating { get; init; }
    public string? Review { get; init; }
    public DateTime? RatedAt { get; init; }
    public string TreatmentName { get; init; } = string.Empty;
    public string TherapistName { get; init; } = string.Empty;
    public string GuestName { get; init; } = string.Empty;
    public string? GuestPhone { get; init; }
    public string? GuestEmail { get; init; }
    public string? RoomNumber { get; init; }
    public bool IsWalkIn { get; init; }
    public bool CanRate { get; init; } = false;
    public Guid? AssignedBy { get; init; }
    public DateTime? AssignedAt { get; init; }
}