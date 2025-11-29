using FluentValidation;
using RoomixOS.Domain.Common.Enums;
using RoomixOS.Domain.Spa.Enums;

namespace RoomixOS.Application.Spa.Request;

public sealed record UpdateTherapistRequest
{
    // User-related fields removed - these are edited in User Management
    // Only spa-specific fields remain
    public string? Bio { get; init; }
    public IReadOnlyList<int> Specializations { get; init; } = [];
    public bool IsActive { get; init; } = true;
    public bool IsRemote { get; init; } = false;
}

public sealed class UpdateTherapistRequestValidator : AbstractValidator<UpdateTherapistRequest>
{
    public UpdateTherapistRequestValidator()
    {
        // Only validate spa-specific fields
        // User-related fields are edited separately in User Management
        RuleFor(x => x.Bio)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Bio));
        RuleFor(x => x.Specializations)
            .NotNull()
            .Must(specs => specs.All(s => Enum.IsDefined(typeof(TherapistSpecialization), s)))
            .WithMessage("All specializations must be valid enum values");
    }
}
