using FluentValidation;

namespace RoomixOS.Application.Spa.Request;

public sealed record AssignAppointmentsRequest
{
    public IReadOnlyList<Guid> AppointmentIds { get; init; } = [];
    /// <summary>
    /// Optional therapist ID for managers to assign to specific therapist.
    /// Must be null for therapist self-assignment.
    /// Required for manager assignments.
    /// </summary>
    public Guid? TherapistId { get; init; }
}

public sealed class AssignAppointmentsRequestValidator : AbstractValidator<AssignAppointmentsRequest>
{
    public AssignAppointmentsRequestValidator()
    {
        RuleFor(x => x.AppointmentIds)
            .NotEmpty()
            .WithMessage("At least one appointment ID is required");

        RuleFor(x => x.TherapistId)
            .Must(id => !id.HasValue || id.Value != Guid.Empty)
            .WithMessage("Therapist ID must be a valid GUID when provided");
    }
}


