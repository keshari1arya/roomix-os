using FluentValidation;

namespace RoomixOS.Application.Spa.Request;

public sealed record CancelAppointmentRequest
{
    public Guid AppointmentId { get; init; }
    public string? Reason { get; init; }
}

public sealed class CancelAppointmentRequestValidator : AbstractValidator<CancelAppointmentRequest>
{
    public CancelAppointmentRequestValidator()
    {
        RuleFor(x => x.AppointmentId).NotEmpty();
        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Reason));
    }
}