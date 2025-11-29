using FluentValidation;

namespace RoomixOS.Application.Auth.Request;

public sealed record RefreshTokenRequest
{
    public required string RefreshToken { get; init; }
}

public sealed class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshTokenRequestValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .WithMessage("Refresh token is required")
            .MinimumLength(32)
            .WithMessage("Invalid refresh token format");
    }
}
