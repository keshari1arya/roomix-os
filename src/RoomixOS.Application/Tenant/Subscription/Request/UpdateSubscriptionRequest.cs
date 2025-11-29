using FluentValidation;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Tenant.Subscription.Request;

/// <summary>
/// Request to update subscription package
/// </summary>
public sealed record UpdateSubscriptionRequest
{
    /// <summary>
    /// New subscription package ID
    /// </summary>
    public Guid PackageId { get; init; }
    
    /// <summary>
    /// Payment method ID (if changing)
    /// </summary>
    public string? PaymentMethodId { get; init; }
    
    /// <summary>
    /// Whether to enable auto-renewal
    /// </summary>
    public bool IsAutoRenewEnabled { get; init; } = true;
}

/// <summary>
/// Validator for UpdateSubscriptionRequest
/// </summary>
public sealed class UpdateSubscriptionRequestValidator : AbstractValidator<UpdateSubscriptionRequest>
{
    public UpdateSubscriptionRequestValidator()
    {
        RuleFor(x => x.PackageId)
            .NotEmpty()
            .WithMessage("Package ID is required");

        RuleFor(x => x.PaymentMethodId)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.PaymentMethodId))
            .WithMessage("Payment method ID cannot exceed 100 characters");
    }
}
