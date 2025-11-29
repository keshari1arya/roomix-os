using FluentValidation;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Request;

public class CreateOrderItemRequest
{
    public Guid MenuItemId { get; set; }
    public int Quantity { get; set; }
    public string? Notes { get; set; }
}

public class CreateOrderRequest
{
    public OrderType OrderType { get; set; } = OrderType.RoomService;
    public Guid MenuId { get; set; }
    public List<CreateOrderItemRequest> Items { get; set; } = new();
    public string? Notes { get; set; }
}

public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.MenuId).NotEmpty();
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).SetValidator(new CreateOrderItemRequestValidator());
        RuleFor(x => x.Notes).MaximumLength(2000).When(x => x.Notes != null);
    }
}

public class CreateOrderItemRequestValidator : AbstractValidator<CreateOrderItemRequest>
{
    public CreateOrderItemRequestValidator()
    {
        RuleFor(x => x.MenuItemId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(50);
        RuleFor(x => x.Notes).MaximumLength(500).When(x => x.Notes != null);
    }
}



