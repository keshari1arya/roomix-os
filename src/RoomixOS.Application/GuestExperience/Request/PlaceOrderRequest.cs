using FluentValidation;

namespace RoomixOS.Application.GuestExperience.Request;

/// <summary>
/// Request to place an order from the guest's cart
/// </summary>
public class PlaceOrderRequest
{
    /// <summary>
    /// Order type - typically RoomService for guest orders
    /// </summary>
    public string OrderType { get; set; } = "RoomService";
    
    /// <summary>
    /// Special instructions or notes for the order
    /// </summary>
    public string? SpecialInstructions { get; set; }
    
    /// <summary>
    /// Requested delivery time (optional, defaults to ASAP)
    /// </summary>
    public DateTime? RequestedDeliveryTime { get; set; }
    
    /// <summary>
    /// Contact phone number for delivery (optional, uses guest profile if available)
    /// </summary>
    public string? ContactPhone { get; set; }
}

/// <summary>
/// Validator for PlaceOrderRequest
/// </summary>
public class PlaceOrderRequestValidator : AbstractValidator<PlaceOrderRequest>
{
    public PlaceOrderRequestValidator()
    {
        RuleFor(x => x.OrderType)
            .NotEmpty()
            .WithMessage("Order type is required")
            .Must(type => new[] { "RoomService", "DineIn", "Takeout" }.Contains(type))
            .WithMessage("Order type must be RoomService, DineIn, or Takeout");
            
        RuleFor(x => x.SpecialInstructions)
            .MaximumLength(2000)
            .WithMessage("Special instructions cannot exceed 2000 characters");
            
        RuleFor(x => x.RequestedDeliveryTime)
            .GreaterThan(DateTime.UtcNow.AddMinutes(-5))
            .WithMessage("Requested delivery time cannot be in the past")
            .When(x => x.RequestedDeliveryTime.HasValue);
            
        RuleFor(x => x.ContactPhone)
            .Matches(@"^\+?[\d\s\-\(\)]+$")
            .WithMessage("Invalid phone number format")
            .When(x => !string.IsNullOrEmpty(x.ContactPhone));
    }
}