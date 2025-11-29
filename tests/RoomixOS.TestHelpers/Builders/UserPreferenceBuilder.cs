using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Tests.Helpers.Builders;

/// <summary>
/// Builder for creating UserPreference test instances
/// </summary>
public class UserPreferenceBuilder
{
    private readonly UserPreference _preference;

    public UserPreferenceBuilder()
    {
        _preference = new UserPreference
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            DefaultHotelId = null,
            Language = "en",
            Theme = "light",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
            UpdatedBy = Guid.NewGuid(),
            DeletedAt = null,
            DeletedBy = null
        };
    }

    public UserPreferenceBuilder WithId(Guid id)
    {
        _preference.Id = id;
        return this;
    }

    public UserPreferenceBuilder WithUserId(Guid userId)
    {
        _preference.UserId = userId;
        return this;
    }

    public UserPreferenceBuilder WithTenantId(Guid tenantId)
    {
        _preference.TenantId = tenantId;
        return this;
    }

    public UserPreferenceBuilder WithDefaultHotelId(Guid? defaultHotelId)
    {
        _preference.DefaultHotelId = defaultHotelId;
        return this;
    }

    public UserPreferenceBuilder WithLanguage(string language)
    {
        _preference.Language = language;
        return this;
    }

    public UserPreferenceBuilder WithTheme(string theme)
    {
        _preference.Theme = theme;
        return this;
    }

    public UserPreferenceBuilder WithCreatedBy(Guid createdBy)
    {
        _preference.CreatedBy = createdBy;
        return this;
    }

    public UserPreferenceBuilder WithUpdatedBy(Guid updatedBy)
    {
        _preference.UpdatedBy = updatedBy;
        return this;
    }

    public UserPreferenceBuilder WithDeletedAt(DateTime? deletedAt)
    {
        _preference.DeletedAt = deletedAt;
        return this;
    }

    public UserPreferenceBuilder WithDeletedBy(Guid? deletedBy)
    {
        _preference.DeletedBy = deletedBy;
        return this;
    }

    public UserPreference Build()
    {
        return _preference;
    }
}
