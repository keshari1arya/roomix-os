using FluentValidation;

namespace RoomixOS.Application.GuestExperience.Request;

/// <summary>
/// Request to change PIN for current session
/// </summary>
public class ChangePinRequest
{
    /// <summary>
    /// New PIN code (must be 4 digits)
    /// </summary>
    public string NewPin { get; set; } = string.Empty;
}

/// <summary>
/// Validator for ChangePinRequest
/// </summary>
public class ChangePinRequestValidator : AbstractValidator<ChangePinRequest>
{
    public ChangePinRequestValidator()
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

