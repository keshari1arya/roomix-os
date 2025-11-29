using FluentValidation;

namespace RoomixOS.Application.Profile.Request;

public sealed record ProfileDetailsRequest{
    public required string Name { get; init; }
    public required string Email { get; init; }
    public string? PhoneNumber { get; init; }
}

public sealed class ProfileDetailsRequestValidator : AbstractValidator<ProfileDetailsRequest>
{
    public ProfileDetailsRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required");
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required")
            .EmailAddress()
            .WithMessage("Invalid email address")
            .MaximumLength(255)
            .WithMessage("Email cannot exceed 255 characters");
        RuleFor(x => x.PhoneNumber)
            .MaximumLength(50)
            .WithMessage("Phone number cannot exceed 50 characters");
    }
}