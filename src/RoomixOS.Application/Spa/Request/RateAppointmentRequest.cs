using FluentValidation;

namespace RoomixOS.Application.Spa.Request;

public sealed record RateAppointmentRequest
{
    public Guid AppointmentId { get; init; }
    public int Rating { get; init; }
    public string? Review { get; init; }
}

public sealed class RateAppointmentRequestValidator : AbstractValidator<RateAppointmentRequest>
{
    public RateAppointmentRequestValidator()
    {
        RuleFor(x => x.AppointmentId).NotEmpty();
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5)
            .WithMessage("Rating must be between 1 and 5");
        RuleFor(x => x.Review)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Review));
    }
}


