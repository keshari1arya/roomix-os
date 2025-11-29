using FluentValidation;
using RoomixOS.Domain.Spa.Constants;
using RoomixOS.Domain.Spa.Enums;

namespace RoomixOS.Application.Spa.Request;

public sealed record CreateTreatmentRequest
{
    public Guid HotelId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public int DurationMinutes { get; init; }
    public decimal BasePrice { get; init; }
    public TreatmentType TreatmentType { get; init; }
    public bool IsActive { get; init; } = true;
}

public sealed class CreateTreatmentRequestValidator : AbstractValidator<CreateTreatmentRequest>
{
    public CreateTreatmentRequestValidator()
    {
        RuleFor(x => x.HotelId).NotEmpty();
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);
        RuleFor(x => x.Description)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0)
            .LessThanOrEqualTo(480) // Max 8 hours
            .Must(d => d % SpaConstants.SlotAlignmentMinutes == 0)
            .WithMessage($"Duration must be divisible by {SpaConstants.SlotAlignmentMinutes} minutes (e.g., 15, 30, 45, 60 minutes).");
        RuleFor(x => x.BasePrice)
            .GreaterThanOrEqualTo(0)
            .LessThan(10000); // Max $10,000
        RuleFor(x => x.TreatmentType)
            .IsInEnum();
    }
}
