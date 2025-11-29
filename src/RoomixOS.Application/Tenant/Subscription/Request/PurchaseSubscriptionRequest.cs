using FluentValidation;
using RoomixOS.Domain.Tenant.Subscription.Enums;

namespace RoomixOS.Application.Tenant.Subscription.Request;

/// <summary>
/// Request to purchase a subscription package (mock payment - always succeeds)
/// </summary>
public sealed record PurchaseSubscriptionRequest
{
    /// <summary>
    /// Selected subscription package tier
    /// </summary>
    public PackageTier PackageTier { get; init; } = PackageTier.Professional;
    
    /// <summary>
    /// Billing contact first name
    /// </summary>
    public string BillingFirstName { get; init; } = string.Empty;
    
    /// <summary>
    /// Billing contact last name
    /// </summary>
    public string BillingLastName { get; init; } = string.Empty;
    
    /// <summary>
    /// Billing contact email
    /// </summary>
    public string BillingEmail { get; init; } = string.Empty;
    
    /// <summary>
    /// Billing address line 1
    /// </summary>
    public string BillingAddress { get; init; } = string.Empty;
    
    /// <summary>
    /// Billing city
    /// </summary>
    public string BillingCity { get; init; } = string.Empty;
    
    /// <summary>
    /// Billing state/province
    /// </summary>
    public string BillingState { get; init; } = string.Empty;
    
    /// <summary>
    /// Billing country
    /// </summary>
    public string BillingCountry { get; init; } = string.Empty;
    
    /// <summary>
    /// Billing postal code
    /// </summary>
    public string BillingPostalCode { get; init; } = string.Empty;
    
    /// <summary>
    /// Whether to start with a trial period
    /// </summary>
    public bool StartWithTrial { get; init; } = true;
    
    /// <summary>
    /// Trial period length in days (default 30)
    /// </summary>
    public int TrialDays { get; init; } = 30;
}

/// <summary>
/// Validator for PurchaseSubscriptionRequest
/// </summary>
public class PurchaseSubscriptionRequestValidator : AbstractValidator<PurchaseSubscriptionRequest>
{
    public PurchaseSubscriptionRequestValidator()
    {
        RuleFor(x => x.PackageTier)
            .IsInEnum().WithMessage("Invalid package tier selected");
        
        RuleFor(x => x.BillingFirstName)
            .NotEmpty().WithMessage("Billing first name is required")
            .Length(1, 100).WithMessage("First name must be between 1 and 100 characters");
        
        RuleFor(x => x.BillingLastName)
            .NotEmpty().WithMessage("Billing last name is required")
            .Length(1, 100).WithMessage("Last name must be between 1 and 100 characters");
        
        RuleFor(x => x.BillingEmail)
            .NotEmpty().WithMessage("Billing email is required")
            .EmailAddress().WithMessage("Billing email must be valid");
        
        RuleFor(x => x.BillingAddress)
            .NotEmpty().WithMessage("Billing address is required")
            .Length(5, 200).WithMessage("Address must be between 5 and 200 characters");
        
        RuleFor(x => x.BillingCity)
            .NotEmpty().WithMessage("Billing city is required")
            .Length(2, 100).WithMessage("City must be between 2 and 100 characters");
        
        RuleFor(x => x.BillingState)
            .NotEmpty().WithMessage("Billing state is required")
            .Length(2, 100).WithMessage("State must be between 2 and 100 characters");
        
        RuleFor(x => x.BillingCountry)
            .NotEmpty().WithMessage("Billing country is required")
            .Length(2, 100).WithMessage("Country must be between 2 and 100 characters");
        
        RuleFor(x => x.BillingPostalCode)
            .NotEmpty().WithMessage("Billing postal code is required")
            .Length(3, 20).WithMessage("Postal code must be between 3 and 20 characters");
        
        RuleFor(x => x.TrialDays)
            .GreaterThan(0).WithMessage("Trial days must be greater than 0")
            .LessThanOrEqualTo(365).WithMessage("Trial days cannot exceed 365");
    }
}
