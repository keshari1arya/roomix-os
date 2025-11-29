using FluentValidation;
using RoomixOS.Domain.Spa.Constants;

namespace RoomixOS.Application.Spa.Request;

public sealed record CreateTreatmentVariantRequest
{
    public string? Name { get; init; }
    public int DurationMinutes { get; init; }
    public decimal? VariantPrice { get; init; }
    public bool IsDefault { get; init; } = false;
}

public sealed class CreateTreatmentVariantRequestValidator : AbstractValidator<CreateTreatmentVariantRequest>
{
    public CreateTreatmentVariantRequestValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.Name));
        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0)
            .LessThanOrEqualTo(480) // Max 8 hours
            .Must(d => d % SpaConstants.SlotAlignmentMinutes == 0)
            .WithMessage($"Duration must be divisible by {SpaConstants.SlotAlignmentMinutes} minutes (e.g., 15, 30, 45, 60 minutes).");
        RuleFor(x => x.VariantPrice)
            .GreaterThanOrEqualTo(0)
            .LessThan(10000) // Max $10,000
            .When(x => x.VariantPrice.HasValue);
    }
}
