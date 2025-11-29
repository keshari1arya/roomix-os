using FluentValidation;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Request;

/// <summary>
/// Request to create a restaurant order from a guest cart
/// </summary>
public class CreateOrderFromCartRequest
{
    /// <summary>
    /// Guest cart ID to convert to order
    /// </summary>
    public Guid GuestCartId { get; set; }
    
    /// <summary>
    /// Guest ID for order association (replaces session token)
    /// </summary>
    public Guid GuestId { get; set; }
    
    /// <summary>
    /// Order type (typically RoomService)
    /// </summary>
    public OrderType OrderType { get; set; } = OrderType.RoomService;
    
    /// <summary>
    /// Special instructions for the order
    /// </summary>
    public string? Notes { get; set; }
    
    /// <summary>
    /// Contact phone for delivery
    /// </summary>
    public string? ContactPhone { get; set; }
}

/// <summary>
/// Validator for CreateOrderFromCartRequest
/// </summary>
public class CreateOrderFromCartRequestValidator : AbstractValidator<CreateOrderFromCartRequest>
{
    public CreateOrderFromCartRequestValidator()
    {
        RuleFor(x => x.GuestCartId)
            .NotEmpty()
            .WithMessage("Guest cart ID is required");
            
        RuleFor(x => x.GuestId)
            .NotEmpty()
            .WithMessage("Guest ID is required");
            
        RuleFor(x => x.OrderType)
            .IsInEnum()
            .WithMessage("Valid order type is required");
            
        RuleFor(x => x.Notes)
            .MaximumLength(2000)
            .WithMessage("Notes cannot exceed 2000 characters");
            
        RuleFor(x => x.ContactPhone)
            .Matches(@"^\+?[\d\s\-\(\)]+$")
            .WithMessage("Invalid phone number format")
            .When(x => !string.IsNullOrEmpty(x.ContactPhone));
    }
}