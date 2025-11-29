using RoomixOS.Application.Tenant.Request;
using RoomixOS.Application.Tenant.Response;
using RoomixOS.Domain.Tenant.Entities;
using RoomixOS.Domain.Tenant.Enums;

namespace RoomixOS.Application.Tenant.Extensions;

/// <summary>
/// Mapping extensions for Tenant entities and DTOs
/// </summary>
public static class TenantMappingExtensions
{
    /// <summary>
    /// Maps a Tenant entity to TenantResponse DTO
    /// </summary>
    public static TenantResponse ToResponse(this Domain.Tenant.Entities.Tenant tenant)
    {
        return new TenantResponse
        {
            Id = tenant.Id,
            Name = tenant.Name,
            Domain = tenant.Domain,
            LegalName = tenant.LegalName,
            BusinessNumber = tenant.BusinessNumber,
            ContactEmail = tenant.ContactEmail,
            ContactPhone = tenant.ContactPhone,
            HeadquartersAddress = tenant.HeadquartersAddress,
            HeadquartersCity = tenant.HeadquartersCity,
            HeadquartersState = tenant.HeadquartersState,
            HeadquartersCountry = tenant.HeadquartersCountry,
            HeadquartersPostalCode = tenant.HeadquartersPostalCode,
            Website = tenant.Website,
            IndustryType = tenant.IndustryType,
            PropertyCount = tenant.PropertyCount,
            BrandLogoUrl = tenant.BrandLogoUrl,
            BrandColorPrimary = tenant.BrandColorPrimary,
            BrandColorSecondary = tenant.BrandColorSecondary,
            Status = tenant.Status,
            IsActive = tenant.IsActive,
            ActivatedAt = tenant.ActivatedAt,
            TrialEndsAt = tenant.TrialEndsAt,
            OnboardingProgress = tenant.OnboardingProgress,
            CreatedAt = tenant.CreatedAt,
            UpdatedAt = tenant.UpdatedAt
        };
    }

    /// <summary>
    /// Maps a RegisterTenantRequest to Tenant entity
    /// </summary>
    public static Domain.Tenant.Entities.Tenant ToEntity(this RegisterTenantRequest request)
    {
        // Generate a domain from the name if not provided
        var domain = GenerateDomainFromName(request.Name);

        return new Domain.Tenant.Entities.Tenant
        {
            Name = request.Name,
            Domain = domain,
            LegalName = request.LegalName ?? request.Name, // Use provided legal name or fallback to name
            BusinessNumber = request.BusinessNumber ?? string.Empty,
            ContactEmail = request.ContactEmail,
            ContactPhone = request.ContactPhone,
            HeadquartersAddress = request.HeadquartersAddress,
            HeadquartersCity = request.HeadquartersCity,
            HeadquartersState = request.HeadquartersState,
            HeadquartersCountry = request.HeadquartersCountry,
            HeadquartersPostalCode = request.HeadquartersPostalCode,
            Website = request.Website ?? string.Empty,
            IndustryType = request.IndustryType ?? "Hotel Chain", // Default value
            PropertyCount = 1, // Default to 1 property
            BrandLogoUrl = request.BrandLogoUrl ?? string.Empty,
            BrandColorPrimary = request.BrandColorPrimary ?? string.Empty,
            BrandColorSecondary = request.BrandColorSecondary ?? string.Empty,
            Status = TenantStatus.PendingSetup,
            IsActive = true,
            OnboardingProgress = 10 // Registration completed
        };
    }

    /// <summary>
    /// Generates a domain identifier from the tenant name
    /// </summary>
    private static string GenerateDomainFromName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return Guid.NewGuid().ToString("N")[..8]; // Fallback to random string

        // Convert to lowercase, remove special characters, replace spaces with hyphens
        var domain = name.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("&", "and")
            .Replace("'", "")
            .Replace("\"", "")
            .Replace(".", "")
            .Replace(",", "")
            .Replace("(", "")
            .Replace(")", "");

        // Remove any remaining non-alphanumeric characters except hyphens
        domain = System.Text.RegularExpressions.Regex.Replace(domain, @"[^a-z0-9-]", "");

        // Remove multiple consecutive hyphens
        domain = System.Text.RegularExpressions.Regex.Replace(domain, @"-+", "-");

        // Remove leading/trailing hyphens
        domain = domain.Trim('-');

        // Ensure it's not empty and add random suffix if too short
        if (string.IsNullOrEmpty(domain) || domain.Length < 3)
        {
            domain = $"tenant-{Guid.NewGuid().ToString("N")[..6]}";
        }

        return domain;
    }

    /// <summary>
    /// Updates a Tenant entity with data from UpdateTenantRequest
    /// </summary>
    public static void UpdateFromRequest(this Domain.Tenant.Entities.Tenant tenant, UpdateTenantRequest request)
    {
        tenant.Name = request.Name;
        tenant.LegalName = request.LegalName ?? request.Name; // Use provided legal name or fallback to name
        tenant.BusinessNumber = request.BusinessNumber;
        tenant.ContactEmail = request.ContactEmail;
        tenant.ContactPhone = request.ContactPhone;
        tenant.HeadquartersAddress = request.HeadquartersAddress;
        tenant.HeadquartersCity = request.HeadquartersCity;
        tenant.HeadquartersState = request.HeadquartersState;
        tenant.HeadquartersCountry = request.HeadquartersCountry;
        tenant.HeadquartersPostalCode = request.HeadquartersPostalCode;
        tenant.Website = request.Website ?? string.Empty;
        tenant.IndustryType = request.IndustryType;
        tenant.BrandLogoUrl = request.BrandLogoUrl ?? string.Empty;
        tenant.BrandColorPrimary = request.BrandColorPrimary ?? string.Empty;
        tenant.BrandColorSecondary = request.BrandColorSecondary ?? string.Empty;
    }

    /// <summary>
    /// Maps a collection of Tenant entities to TenantResponse DTOs
    /// </summary>
    public static List<TenantResponse> ToResponseList(this IEnumerable<Domain.Tenant.Entities.Tenant> tenants)
    {
        return tenants.Select(t => t.ToResponse()).ToList();
    }
}
