using FluentValidation;

namespace RoomixOS.Application.Restaurant.Request;

/// <summary>
/// Request for starting delivery (marking order as out for delivery)
/// </summary>
public class DeliveryStartRequest
{
    /// <summary>
    /// Optional notes about the delivery
    /// </summary>
    public string? Notes { get; set; }
    
    /// <summary>
    /// ID of the delivery person handling the delivery
    /// </summary>
    public string? DeliveryPersonId { get; set; }
    
    /// <summary>
    /// Estimated delivery time in minutes
    /// </summary>
    public int? EstimatedDeliveryTimeMinutes { get; set; }
}

/// <summary>
/// Validator for DeliveryStartRequest - following AGENTS.md requirement to keep validator with DTO
/// </summary>
public class DeliveryStartRequestValidator : AbstractValidator<DeliveryStartRequest>
{
    public DeliveryStartRequestValidator()
    {
        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .WithMessage("Notes cannot exceed 500 characters");
            
        RuleFor(x => x.DeliveryPersonId)
            .MaximumLength(100)
            .WithMessage("Delivery person ID cannot exceed 100 characters");
            
        RuleFor(x => x.EstimatedDeliveryTimeMinutes)
            .GreaterThan(0)
            .LessThanOrEqualTo(300) // Max 5 hours
            .WithMessage("Estimated delivery time must be between 1 and 300 minutes")
            .When(x => x.EstimatedDeliveryTimeMinutes.HasValue);
    }
}