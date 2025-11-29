using RoomixOS.Domain.Spa.Enums;

namespace RoomixOS.Application.Spa.Request;

public sealed record GetAppointmentsRequest
{
    public DateTime? DateFrom { get; init; }
    public DateTime? DateTo { get; init; }
    public AppointmentStatus? Status { get; init; }
    public Guid? TherapistId { get; init; }
    public bool MyAppointmentsOnly { get; init; } = false;
}


