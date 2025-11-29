using RoomixOS.Domain.Tenant.Enums;

namespace RoomixOS.Application.Tenant.Response;

/// <summary>
/// Response containing tenant/hotel group information
/// </summary>
public sealed record TenantResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Domain { get; init; } = string.Empty;
    public string LegalName { get; init; } = string.Empty;
    public string BusinessNumber { get; init; } = string.Empty;
    public string ContactEmail { get; init; } = string.Empty;
    public string ContactPhone { get; init; } = string.Empty;
    public string HeadquartersAddress { get; init; } = string.Empty;
    public string HeadquartersCity { get; init; } = string.Empty;
    public string HeadquartersState { get; init; } = string.Empty;
    public string HeadquartersCountry { get; init; } = string.Empty;
    public string HeadquartersPostalCode { get; init; } = string.Empty;
    public string Website { get; init; } = string.Empty;
    public string IndustryType { get; init; } = string.Empty;
    public int PropertyCount { get; init; }
    public string BrandLogoUrl { get; init; } = string.Empty;
    public string BrandColorPrimary { get; init; } = string.Empty;
    public string BrandColorSecondary { get; init; } = string.Empty;
    public TenantStatus Status { get; init; }
    public bool IsActive { get; init; }
    public DateTime? ActivatedAt { get; init; }
    public DateTime? TrialEndsAt { get; init; }
    public int OnboardingProgress { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}
