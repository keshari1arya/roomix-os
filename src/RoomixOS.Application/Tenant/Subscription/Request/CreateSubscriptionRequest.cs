using FluentValidation;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Tenant.Subscription.Request;

/// <summary>
/// Request to create a new subscription for a tenant
/// </summary>
public sealed record CreateSubscriptionRequest
{
    /// <summary>
    /// Subscription package ID
    /// </summary>
    public Guid PackageId { get; init; }
    
    /// <summary>
    /// Payment method ID from payment provider
    /// </summary>
    public string? PaymentMethodId { get; init; }
    
    /// <summary>
    /// Whether to start as trial subscription
    /// </summary>
    public bool StartAsTrial { get; init; } = true;
    
    /// <summary>
    /// Trial period in days (default 30)
    /// </summary>
    public int TrialDays { get; init; } = 30;
}

/// <summary>
/// Validator for CreateSubscriptionRequest
/// </summary>
public sealed class CreateSubscriptionRequestValidator : AbstractValidator<CreateSubscriptionRequest>
{
    public CreateSubscriptionRequestValidator()
    {
        RuleFor(x => x.PackageId)
            .NotEmpty()
            .WithMessage("Package ID is required");

        RuleFor(x => x.TrialDays)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(365)
            .WithMessage("Trial days must be between 0 and 365");

        RuleFor(x => x.PaymentMethodId)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.PaymentMethodId))
            .WithMessage("Payment method ID cannot exceed 100 characters");
    }
}
