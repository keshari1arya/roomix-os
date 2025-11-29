using FluentValidation;

namespace RoomixOS.Application.Tenant.Request;

/// <summary>
/// Request to register a new hotel group/chain (tenant)
/// </summary>
public sealed record RegisterTenantRequest
{
    /// <summary>
    /// Hotel group/chain name (e.g., "Marriott International")
    /// </summary>
    public string Name { get; init; } = string.Empty;
    
    /// <summary>
    /// Domain identifier for the hotel chain (e.g., "taj", "lemontree", "marriott")
    /// </summary>
    public string Domain { get; init; } = string.Empty;
    
    /// <summary>
    /// Business/Legal name of the hotel group (optional, defaults to Name)
    /// </summary>
    public string? LegalName { get; init; }
    
    /// <summary>
    /// Business registration number or tax ID (optional)
    /// </summary>
    public string? BusinessNumber { get; init; }
    
    /// <summary>
    /// Primary contact email for the hotel group
    /// </summary>
    public string ContactEmail { get; init; } = string.Empty;
    
    /// <summary>
    /// Primary contact phone number
    /// </summary>
    public string ContactPhone { get; init; } = string.Empty;
    
    /// <summary>
    /// Headquarters address
    /// </summary>
    public string HeadquartersAddress { get; init; } = string.Empty;
    
    /// <summary>
    /// City of headquarters
    /// </summary>
    public string HeadquartersCity { get; init; } = string.Empty;
    
    /// <summary>
    /// State/Province of headquarters
    /// </summary>
    public string HeadquartersState { get; init; } = string.Empty;
    
    /// <summary>
    /// Country of headquarters
    /// </summary>
    public string HeadquartersCountry { get; init; } = string.Empty;
    
    /// <summary>
    /// Postal/ZIP code of headquarters
    /// </summary>
    public string HeadquartersPostalCode { get; init; } = string.Empty;
    
    /// <summary>
    /// Website URL of the hotel group (optional)
    /// </summary>
    public string? Website { get; init; }
    
    /// <summary>
    /// Industry type (optional, defaults to "Hotel Chain")
    /// </summary>
    public string? IndustryType { get; init; }
    
    /// <summary>
    /// Primary brand/logo URL (optional)
    /// </summary>
    public string? BrandLogoUrl { get; init; }
    
    /// <summary>
    /// Primary brand color (hex code, optional)
    /// </summary>
    public string? BrandColorPrimary { get; init; }
    
    /// <summary>
    /// Secondary brand color (hex code, optional)
    /// </summary>
    public string? BrandColorSecondary { get; init; }
}

/// <summary>
/// Validator for RegisterTenantRequest
/// </summary>
public class RegisterTenantRequestValidator : AbstractValidator<RegisterTenantRequest>
{
    public RegisterTenantRequestValidator()
    {
        // Tenant Information Validation
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Hotel group name is required")
            .Length(2, 100).WithMessage("Hotel group name must be between 2 and 100 characters");
        
        RuleFor(x => x.Domain)
            .NotEmpty().WithMessage("Domain identifier is required")
            .Length(2, 50).WithMessage("Domain must be between 2 and 50 characters")
            .Matches(@"^[a-z0-9-]+$").WithMessage("Domain can only contain lowercase letters, numbers, and hyphens");
        
        RuleFor(x => x.ContactEmail)
            .NotEmpty().WithMessage("Contact email is required")
            .EmailAddress().WithMessage("Contact email must be valid");
        
        RuleFor(x => x.ContactPhone)
            .NotEmpty().WithMessage("Contact phone is required")
            .Length(10, 20).WithMessage("Phone number must be between 10 and 20 characters");
        
        // Address Validation
        RuleFor(x => x.HeadquartersAddress)
            .NotEmpty().WithMessage("Headquarters address is required")
            .Length(5, 200).WithMessage("Address must be between 5 and 200 characters");
        
        RuleFor(x => x.HeadquartersCity)
            .NotEmpty().WithMessage("City is required")
            .Length(2, 100).WithMessage("City must be between 2 and 100 characters");
        
        RuleFor(x => x.HeadquartersState)
            .NotEmpty().WithMessage("State/Province is required")
            .Length(2, 100).WithMessage("State must be between 2 and 100 characters");
        
        RuleFor(x => x.HeadquartersCountry)
            .NotEmpty().WithMessage("Country is required")
            .Length(2, 100).WithMessage("Country must be between 2 and 100 characters");
        
        RuleFor(x => x.HeadquartersPostalCode)
            .NotEmpty().WithMessage("Postal code is required")
            .Length(3, 20).WithMessage("Postal code must be between 3 and 20 characters");
        
        // Optional field validations
        RuleFor(x => x.LegalName)
            .Length(2, 100).WithMessage("Legal name must be between 2 and 100 characters")
            .When(x => !string.IsNullOrEmpty(x.LegalName));
        
        RuleFor(x => x.BusinessNumber)
            .Length(5, 50).WithMessage("Business number must be between 5 and 50 characters")
            .When(x => !string.IsNullOrEmpty(x.BusinessNumber));
        
        RuleFor(x => x.Website)
            .Must(BeValidUrlOrEmpty).WithMessage("Website must be a valid URL");
        
        RuleFor(x => x.IndustryType)
            .Length(2, 100).WithMessage("Industry type must be between 2 and 100 characters")
            .When(x => !string.IsNullOrEmpty(x.IndustryType));
        
        RuleFor(x => x.BrandLogoUrl)
            .Must(BeValidUrlOrEmpty).WithMessage("Brand logo URL must be a valid URL");
        
        RuleFor(x => x.BrandColorPrimary)
            .Must(BeValidColorOrEmpty).WithMessage("Primary brand color must be a valid hex color");
        
        RuleFor(x => x.BrandColorSecondary)
            .Must(BeValidColorOrEmpty).WithMessage("Secondary brand color must be a valid hex color");
    }
    
    private static bool BeValidUrlOrEmpty(string? url)
    {
        if (string.IsNullOrEmpty(url)) return true;
        return Uri.TryCreate(url, UriKind.Absolute, out _);
    }
    
    private static bool BeValidColorOrEmpty(string? color)
    {
        if (string.IsNullOrEmpty(color)) return true;
        return System.Text.RegularExpressions.Regex.IsMatch(color, @"^#[0-9A-Fa-f]{6}$");
    }
}
