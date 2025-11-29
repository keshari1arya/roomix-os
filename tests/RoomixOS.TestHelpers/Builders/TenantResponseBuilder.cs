using RoomixOS.Application.Tenant.Response;
using RoomixOS.Domain.Tenant.Enums;

namespace RoomixOS.TestHelpers.Builders;

/// <summary>
/// Test data builder for creating TenantResponse objects with valid defaults
/// </summary>
public class TenantResponseBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _name = "Test Hotel Group";
    private string _domain = "testhotelgroup.com";
    private string _legalName = "Test Hotel Group LLC";
    private string _businessNumber = "12345678";
    private string _contactEmail = "contact@testhotelgroup.com";
    private string _contactPhone = "+1-555-0100";
    private string _headquartersAddress = "100 Business Ave";
    private string _headquartersCity = "Business City";
    private string _headquartersState = "BC";
    private string _headquartersCountry = "USA";
    private string _headquartersPostalCode = "10001";
    private string _website = "https://www.testhotelgroup.com";
    private string _industryType = "Hospitality";
    private int _propertyCount = 5;
    private string _brandLogoUrl = "https://cdn.testhotelgroup.com/logo.png";
    private string _brandColorPrimary = "#003366";
    private string _brandColorSecondary = "#66CCFF";
    private TenantStatus _status = TenantStatus.Active;
    private bool _isActive = true;
    private DateTime? _activatedAt = DateTime.UtcNow.AddDays(-20);
    private DateTime? _trialEndsAt = null;
    private int _onboardingProgress = 100;
    private DateTime _createdAt = DateTime.UtcNow.AddDays(-30);
    private DateTime _updatedAt = DateTime.UtcNow.AddDays(-1);

    public TenantResponseBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public TenantResponseBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public TenantResponseBuilder WithDomain(string domain)
    {
        _domain = domain;
        return this;
    }

    public TenantResponseBuilder WithLegalName(string legalName)
    {
        _legalName = legalName;
        return this;
    }

    public TenantResponseBuilder WithContactEmail(string contactEmail)
    {
        _contactEmail = contactEmail;
        return this;
    }

    public TenantResponseBuilder WithContactPhone(string contactPhone)
    {
        _contactPhone = contactPhone;
        return this;
    }

    public TenantResponseBuilder WithPropertyCount(int propertyCount)
    {
        _propertyCount = propertyCount;
        return this;
    }

    public TenantResponseBuilder WithStatus(TenantStatus status)
    {
        _status = status;
        return this;
    }

    public TenantResponseBuilder WithIsActive(bool isActive)
    {
        _isActive = isActive;
        return this;
    }

    public TenantResponseBuilder WithOnboardingProgress(int onboardingProgress)
    {
        _onboardingProgress = onboardingProgress;
        return this;
    }

    public TenantResponseBuilder WithTrialEndsAt(DateTime? trialEndsAt)
    {
        _trialEndsAt = trialEndsAt;
        return this;
    }

    public TenantResponseBuilder WithHeadquartersAddress(string address, string city, string state, string country, string postalCode)
    {
        _headquartersAddress = address;
        _headquartersCity = city;
        _headquartersState = state;
        _headquartersCountry = country;
        _headquartersPostalCode = postalCode;
        return this;
    }

    public TenantResponse Build()
    {
        return new TenantResponse
        {
            Id = _id,
            Name = _name,
            Domain = _domain,
            LegalName = _legalName,
            BusinessNumber = _businessNumber,
            ContactEmail = _contactEmail,
            ContactPhone = _contactPhone,
            HeadquartersAddress = _headquartersAddress,
            HeadquartersCity = _headquartersCity,
            HeadquartersState = _headquartersState,
            HeadquartersCountry = _headquartersCountry,
            HeadquartersPostalCode = _headquartersPostalCode,
            Website = _website,
            IndustryType = _industryType,
            PropertyCount = _propertyCount,
            BrandLogoUrl = _brandLogoUrl,
            BrandColorPrimary = _brandColorPrimary,
            BrandColorSecondary = _brandColorSecondary,
            Status = _status,
            IsActive = _isActive,
            ActivatedAt = _activatedAt,
            TrialEndsAt = _trialEndsAt,
            OnboardingProgress = _onboardingProgress,
            CreatedAt = _createdAt,
            UpdatedAt = _updatedAt
        };
    }

    /// <summary>
    /// Creates an enterprise hotel group
    /// </summary>
    public static TenantResponse EnterpriseHotelGroup() =>
        new TenantResponseBuilder()
            .WithName("Global Hotels International")
            .WithDomain("globalhotels.com")
            .WithLegalName("Global Hotels International Corp")
            .WithPropertyCount(50)
            .WithStatus(TenantStatus.Active)
            .WithOnboardingProgress(100)
            .Build();

    /// <summary>
    /// Creates a small hotel group
    /// </summary>
    public static TenantResponse SmallHotelGroup() =>
        new TenantResponseBuilder()
            .WithName("Boutique Hotels Ltd")
            .WithDomain("boutiquehotels.com")
            .WithLegalName("Boutique Hotels Limited")
            .WithPropertyCount(3)
            .WithStatus(TenantStatus.Active)
            .WithOnboardingProgress(85)
            .Build();

    /// <summary>
    /// Creates a tenant in trial period
    /// </summary>
    public static TenantResponse TrialTenant() =>
        new TenantResponseBuilder()
            .WithName("New Hotel Venture")
            .WithDomain("newhotelventure.com")
            .WithStatus(TenantStatus.Active)
            .WithTrialEndsAt(DateTime.UtcNow.AddDays(14))
            .WithOnboardingProgress(60)
            .WithPropertyCount(1)
            .Build();

    /// <summary>
    /// Creates a list of default tenants
    /// </summary>
    public static List<TenantResponse> DefaultTenants() =>
        new List<TenantResponse>
        {
            EnterpriseHotelGroup(),
            SmallHotelGroup()
        };
}
