using FluentValidation;

namespace RoomixOS.Application.GuestExperience.Request;

public class AddCartItemRequest
{
    public Guid MenuItemId { get; set; }
    public int Quantity { get; set; } = 1;
    public string? SpecialInstructions { get; set; }
}

public class AddCartItemRequestValidator : AbstractValidator<AddCartItemRequest>
{
    public AddCartItemRequestValidator()
    {
        RuleFor(x => x.MenuItemId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(50);
        RuleFor(x => x.SpecialInstructions).MaximumLength(500).When(x => x.SpecialInstructions != null);
    }
}
