using FluentValidation;

namespace RoomixOS.Application.GuestExperience.Request;

public class UpdateCartItemRequest
{
    public int Quantity { get; set; }
    public string? SpecialInstructions { get; set; }
}

public class UpdateCartItemRequestValidator : AbstractValidator<UpdateCartItemRequest>
{
    public UpdateCartItemRequestValidator()
    {
        RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(50);
        RuleFor(x => x.SpecialInstructions).MaximumLength(500).When(x => x.SpecialInstructions != null);
    }
}