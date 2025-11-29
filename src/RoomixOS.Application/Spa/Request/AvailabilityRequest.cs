using FluentValidation;

namespace RoomixOS.Application.Spa.Request;

public sealed record AvailabilityRequest
{
    public Guid TherapistId { get; init; }
    public DateOnly Date { get; init; }
}

public sealed class AvailabilityRequestValidator : AbstractValidator<AvailabilityRequest>
{
    public AvailabilityRequestValidator()
    {
        RuleFor(x => x.TherapistId).NotEmpty();
        RuleFor(x => x.Date)
            .Must(d => d.ToDateTime(TimeOnly.MinValue) >= DateTime.UtcNow.Date.AddDays(-1))
            .WithMessage("Date must not be far in the past");
    }
}