using FluentValidation;
using RoomixOS.Domain.Spa.Constants;
using RoomixOS.Domain.Spa.Enums;

namespace RoomixOS.Application.Spa.Request;

public sealed record BookAppointmentRequest
{
    public Guid TreatmentId { get; init; }
    public Guid? TherapistId { get; init; }
    public Guid GuestSessionId { get; init; }
    public Guid? VariantId { get; init; }
    public DateTime DesiredStartUtc { get; init; }
    public GenderPreference GenderPreference { get; init; } = GenderPreference.NoPreference;
    public string? CustomizationNotes { get; init; }
}

public sealed class BookAppointmentRequestValidator : AbstractValidator<BookAppointmentRequest>
{
    public BookAppointmentRequestValidator()
    {
        RuleFor(x => x.TreatmentId).NotEmpty();
        RuleFor(x => x.VariantId)
            .Must(_ => true); // optional, validated in service if provided
        RuleFor(x => x.DesiredStartUtc)
            .Must(d => d > DateTime.UtcNow.AddHours(SpaConstants.BookingLeadTimeHours))
            .WithMessage(x => $"Desired start time {x.DesiredStartUtc:O} must be at least {SpaConstants.BookingLeadTimeHours} hours from now (UTC). Note: Service-level validation will use hotel-specific booking lead time.");
        RuleFor(x => x.CustomizationNotes)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.CustomizationNotes));
    }
}