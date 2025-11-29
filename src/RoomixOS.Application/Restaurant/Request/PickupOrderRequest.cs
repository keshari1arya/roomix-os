using FluentValidation;

namespace RoomixOS.Application.Restaurant.Request;

/// <summary>
/// Request for marking an order as picked up by delivery personnel
/// </summary>
public class PickupOrderRequest
{
    /// <summary>
    /// Optional notes about the pickup
    /// </summary>
    public string? Notes { get; set; }
    
    /// <summary>
    /// ID of the delivery person picking up the order
    /// </summary>
    public string? DeliveryPersonId { get; set; }
}

/// <summary>
/// Validator for PickupOrderRequest - following AGENTS.md requirement to keep validator with DTO
/// </summary>
public class PickupOrderRequestValidator : AbstractValidator<PickupOrderRequest>
{
    public PickupOrderRequestValidator()
    {
        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .WithMessage("Notes cannot exceed 500 characters");
            
        RuleFor(x => x.DeliveryPersonId)
            .MaximumLength(100)
            .WithMessage("Delivery person ID cannot exceed 100 characters");
    }
}