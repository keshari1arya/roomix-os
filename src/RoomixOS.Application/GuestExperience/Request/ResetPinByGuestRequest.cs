using FluentValidation;

namespace RoomixOS.Application.GuestExperience.Request;

/// <summary>
/// Request to reset PIN by guest (for mandatory PIN reset flow)
/// </summary>
public class ResetPinByGuestRequest
{
    /// <summary>
    /// New PIN code (must be 4 digits and different from current PIN)
    /// </summary>
    public string NewPin { get; set; } = string.Empty;
}

/// <summary>
/// Validator for ResetPinByGuestRequest
/// </summary>
public class ResetPinByGuestRequestValidator : AbstractValidator<ResetPinByGuestRequest>
{
    public ResetPinByGuestRequestValidator()
    {
        RuleFor(x => x.NewPin)
            .NotEmpty()
            .WithMessage("New PIN is required")
            .Length(4, 4)
            .WithMessage("PIN must be exactly 4 digits")
            .Matches(@"^\d{4}$")
            .WithMessage("PIN must contain only digits");
    }
}

