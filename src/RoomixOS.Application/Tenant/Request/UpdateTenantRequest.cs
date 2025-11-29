using FluentValidation;

namespace RoomixOS.Application.Tenant.Request;

/// <summary>
/// Request to update tenant information
/// </summary>
public sealed record UpdateTenantRequest
{
    public string Name { get; init; } = string.Empty;
    public string? LegalName { get; init; }
    public string BusinessNumber { get; init; } = string.Empty;
    public string ContactEmail { get; init; } = string.Empty;
    public string ContactPhone { get; init; } = string.Empty;
    public string HeadquartersAddress { get; init; } = string.Empty;
    public string HeadquartersCity { get; init; } = string.Empty;
    public string HeadquartersState { get; init; } = string.Empty;
    public string HeadquartersCountry { get; init; } = string.Empty;
    public string HeadquartersPostalCode { get; init; } = string.Empty;
    public string? Website { get; init; }
    public string IndustryType { get; init; } = string.Empty;
    public string? BrandLogoUrl { get; init; }
    public string? BrandColorPrimary { get; init; }
    public string? BrandColorSecondary { get; init; }
}

/// <summary>
/// Validator for UpdateTenantRequest
/// </summary>
public class UpdateTenantRequestValidator : AbstractValidator<UpdateTenantRequest>
{
    public UpdateTenantRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Hotel group name is required")
            .Length(2, 100).WithMessage("Hotel group name must be between 2 and 100 characters");
        
        RuleFor(x => x.LegalName)
            .Length(2, 100).WithMessage("Legal name must be between 2 and 100 characters")
            .When(x => !string.IsNullOrEmpty(x.LegalName));
        
        RuleFor(x => x.ContactEmail)
            .NotEmpty().WithMessage("Contact email is required")
            .EmailAddress().WithMessage("Contact email must be valid");
        
        RuleFor(x => x.ContactPhone)
            .NotEmpty().WithMessage("Contact phone is required")
            .Length(10, 20).WithMessage("Phone number must be between 10 and 20 characters");
        
        RuleFor(x => x.Website)
            .Must(BeValidUrlOrEmpty).WithMessage("Website must be a valid URL");
        
        RuleFor(x => x.BrandLogoUrl)
            .Must(BeValidUrlOrEmpty).WithMessage("Brand logo URL must be a valid URL");
            
        RuleFor(x => x.BrandColorPrimary)
            .Must(BeValidColorOrEmpty).WithMessage("Primary color must be a valid hex color");
            
        RuleFor(x => x.BrandColorSecondary)
            .Must(BeValidColorOrEmpty).WithMessage("Secondary color must be a valid hex color");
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
