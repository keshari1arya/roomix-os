using FluentValidation;
using RoomixOS.Domain.Spa.Constants;

namespace RoomixOS.Application.Spa.Request;

public sealed record UpdateAppointmentRequest
{
    public DateTime StartUtc { get; init; }
    public Guid? TherapistId { get; init; }
    public string? CustomizationNotes { get; init; }
}

public sealed class UpdateAppointmentRequestValidator : AbstractValidator<UpdateAppointmentRequest>
{
    public UpdateAppointmentRequestValidator()
    {
        RuleFor(x => x.StartUtc)
            .Must(d => d > DateTime.UtcNow.AddHours(SpaConstants.CancellationWindowHours))
            .WithMessage($"Appointment start time must be at least {SpaConstants.CancellationWindowHours} hours in the future. Note: Service-level validation will use hotel-specific cancellation window.");

        RuleFor(x => x.CustomizationNotes)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.CustomizationNotes));
    }
}

