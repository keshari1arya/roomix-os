using FluentValidation;

namespace RoomixOS.Application.Hotels.Request;

/// <summary>
/// Request to extend a guest's stay
/// </summary>
public class ExtendStayRequest
{
    /// <summary>
    /// New checkout date
    /// </summary>
    public DateTime NewCheckOutDate { get; set; }
}

/// <summary>
/// Validator for ExtendStayRequest
/// </summary>
public class ExtendStayRequestValidator : AbstractValidator<ExtendStayRequest>
{
    public ExtendStayRequestValidator()
    {
        RuleFor(x => x.NewCheckOutDate)
            .NotEmpty()
            .WithMessage("New checkout date is required")
            .Must(BeInFuture)
            .WithMessage("New checkout date must be in the future");
    }

    private static bool BeInFuture(DateTime date)
    {
        return date > DateTime.UtcNow;
    }
}

