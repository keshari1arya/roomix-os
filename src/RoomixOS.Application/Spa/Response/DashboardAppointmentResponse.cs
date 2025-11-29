namespace RoomixOS.Application.Spa.Response;

public sealed record DashboardAppointmentResponse
{
    public Guid Id { get; init; }
    public Guid TreatmentId { get; init; }
    public string TreatmentName { get; init; } = string.Empty;
    public Guid TherapistId { get; init; }
    public string TherapistName { get; init; } = string.Empty;
    public DateTime StartUtc { get; init; }
    public DateTime EndUtc { get; init; }
    public int SessionDurationMinutes { get; init; }
    public int Status { get; init; }
    public string? CustomizationNotes { get; init; }
    public string? GuestName { get; init; }
    public bool IsAssigned { get; init; }
    public DateTime? AssignedAt { get; init; }
}

