using FluentValidation;

namespace RoomixOS.Application.Tenant.Subscription.Request;

/// <summary>
/// Request to cancel subscription
/// </summary>
public sealed record CancelSubscriptionRequest
{
    /// <summary>
    /// Reason for cancellation
    /// </summary>
    public string? CancellationReason { get; init; }
    
    /// <summary>
    /// Whether to cancel immediately or at end of billing period
    /// </summary>
    public bool CancelImmediately { get; init; } = false;
}

/// <summary>
/// Validator for CancelSubscriptionRequest
/// </summary>
public sealed class CancelSubscriptionRequestValidator : AbstractValidator<CancelSubscriptionRequest>
{
    public CancelSubscriptionRequestValidator()
    {
        RuleFor(x => x.CancellationReason)
            .MaximumLength(500)
            .WithMessage("Cancellation reason cannot exceed 500 characters");
    }
}