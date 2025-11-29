using FluentValidation;

namespace RoomixOS.Application.Spa.Request;

/// <summary>
/// Request payload for spa instant bookings created by staff
/// </summary>
public sealed record InstantBookAppointmentRequest
{
    public Guid TreatmentId { get; init; }
    public Guid? VariantId { get; init; }
    public Guid? TherapistId { get; init; }
    public Guid? RoomId { get; init; }
    public DateTime StartUtc { get; init; }
    public string? GuestName { get; init; }
    public string? GuestPhone { get; init; }
    public string? GuestEmail { get; init; }
    public string? CustomizationNotes { get; init; }
    public bool NotifyGuest { get; init; } = true;
}

public sealed class InstantBookAppointmentRequestValidator : AbstractValidator<InstantBookAppointmentRequest>
{
    public InstantBookAppointmentRequestValidator()
    {
        RuleFor(x => x.TreatmentId).NotEmpty();
        RuleFor(x => x.StartUtc)
            .Must(start => start > DateTime.UtcNow.AddMinutes(-1))
            .WithMessage("Start time must be in the future.");

        RuleFor(x => x.CustomizationNotes)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.CustomizationNotes));

        When(x => !x.RoomId.HasValue, () =>
        {
            RuleFor(x => x.GuestName)
                .NotEmpty()
                .WithMessage("Guest name is required for walk-in bookings.");

            RuleFor(x => x.GuestPhone)
                .NotEmpty()
                .WithMessage("Guest phone is required for walk-in bookings.");
        });

        RuleFor(x => x.GuestEmail)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.GuestEmail));
    }
}

