using FluentValidation;

namespace RoomixOS.Application.Auth.Request;

public sealed record ChangePasswordRequest
{
    public required string CurrentPassword { get; init; }
    public required string NewPassword { get; init; }
    public required string ConfirmNewPassword { get; init; }
}

public sealed class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty()
            .WithMessage("Current password is required");

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .WithMessage("New password is required")
            .MinimumLength(8)
            .WithMessage("New password must be at least 8 characters long")
            .MaximumLength(100)
            .WithMessage("New password cannot exceed 100 characters")
            .Must(HaveValidPasswordStrength)
            .WithMessage("New password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character")
            .NotEqual(x => x.CurrentPassword)
            .WithMessage("New password must be different from the current password");

        RuleFor(x => x.ConfirmNewPassword)
            .NotEmpty()
            .WithMessage("Password confirmation is required")
            .Equal(x => x.NewPassword)
            .WithMessage("New password and confirmation password do not match");
    }

    private static bool HaveValidPasswordStrength(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false;

        return password.Any(char.IsUpper) &&
               password.Any(char.IsLower) &&
               password.Any(char.IsDigit) &&
               password.Any(c => "@$!%*?&".Contains(c));
    }
}
