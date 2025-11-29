using FluentValidation;
using RoomixOS.Domain.Common.Enums;
using RoomixOS.Domain.Spa.Enums;

namespace RoomixOS.Application.Spa.Request;

public sealed record CreateTherapistRequest
{
    public Guid HotelId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Bio { get; init; }
    public IReadOnlyList<int> Specializations { get; init; } = [];
    public Gender? Gender { get; init; }
    public bool IsActive { get; init; } = true;
    public bool IsRemote { get; init; } = false;
    // Optional fields for user creation (only used if user doesn't exist)
    public string? Password { get; init; }
    public string? ConfirmPassword { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Department { get; init; }
}

public sealed class CreateTherapistRequestValidator : AbstractValidator<CreateTherapistRequest>
{
    public CreateTherapistRequestValidator()
    {
        RuleFor(x => x.HotelId).NotEmpty();
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(50);
        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(50);
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(100);
        RuleFor(x => x.Bio)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Bio));
        RuleFor(x => x.Specializations)
            .NotNull()
            .Must(specs => specs.All(s => Enum.IsDefined(typeof(TherapistSpecialization), s)))
            .WithMessage("All specializations must be valid enum values");
        RuleFor(x => x.Gender)
            .IsInEnum()
            .When(x => x.Gender.HasValue);
    }
}
