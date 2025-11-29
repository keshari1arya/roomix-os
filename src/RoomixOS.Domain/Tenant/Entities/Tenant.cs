using RoomixOS.Domain.Common;
using RoomixOS.Domain.Tenant.Enums;

namespace RoomixOS.Domain.Tenant.Entities;

/// <summary>
/// Represents a hotel group/chain (tenant) in the multi-tenant system
/// </summary>
public class Tenant : BaseAuditableEntity
{
    /// <summary>
    /// Hotel group/chain name (e.g., "Marriott International", "Hilton Hotels")
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Unique domain identifier for the tenant (e.g., "marriott", "hilton")
    /// </summary>
    public string Domain { get; set; } = string.Empty;

    /// <summary>
    /// Business/Legal name of the hotel group
    /// </summary>
    public string LegalName { get; set; } = string.Empty;

    /// <summary>
    /// Business registration number or tax ID
    /// </summary>
    public string BusinessNumber { get; set; } = string.Empty;

    /// <summary>
    /// Primary contact email for the hotel group
    /// </summary>
    public string ContactEmail { get; set; } = string.Empty;

    /// <summary>
    /// Primary contact phone number
    /// </summary>
    public string ContactPhone { get; set; } = string.Empty;

    /// <summary>
    /// Headquarters address
    /// </summary>
    public string HeadquartersAddress { get; set; } = string.Empty;

    /// <summary>
    /// City of headquarters
    /// </summary>
    public string HeadquartersCity { get; set; } = string.Empty;

    /// <summary>
    /// State/Province of headquarters
    /// </summary>
    public string HeadquartersState { get; set; } = string.Empty;

    /// <summary>
    /// Country of headquarters
    /// </summary>
    public string HeadquartersCountry { get; set; } = string.Empty;

    /// <summary>
    /// Postal/ZIP code of headquarters
    /// </summary>
    public string HeadquartersPostalCode { get; set; } = string.Empty;

    /// <summary>
    /// Website URL of the hotel group
    /// </summary>
    public string Website { get; set; } = string.Empty;

    /// <summary>
    /// Industry type (Hotel Chain, Independent Hotel, Resort Group, etc.)
    /// </summary>
    public string IndustryType { get; set; } = string.Empty;

    /// <summary>
    /// Number of properties in the hotel group
    /// </summary>
    public int PropertyCount { get; set; } = 0;

    /// <summary>
    /// Primary brand/logo URL
    /// </summary>
    public string BrandLogoUrl { get; set; } = string.Empty;

    /// <summary>
    /// Primary brand color (hex code)
    /// </summary>
    public string BrandColorPrimary { get; set; } = string.Empty;

    /// <summary>
    /// Secondary brand color (hex code)
    /// </summary>
    public string BrandColorSecondary { get; set; } = string.Empty;

    /// <summary>
    /// Tenant registration status
    /// </summary>
    public TenantStatus Status { get; set; } = TenantStatus.PendingSetup;

    /// <summary>
    /// Whether the tenant is active and operational
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Tenant activation date
    /// </summary>
    public DateTime? ActivatedAt { get; set; }

    /// <summary>
    /// Trial period end date (if applicable)
    /// </summary>
    public DateTime? TrialEndsAt { get; set; }

    /// <summary>
    /// Onboarding completion percentage (0-100)
    /// </summary>
    public int OnboardingProgress { get; set; } = 0;

    // Note: Hotels are accessed via HotelService.GetHotelsByTenantAsync(tenantId)
    // Removed cross-module navigation property for proper module isolation
}
