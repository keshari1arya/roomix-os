using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Auth.UserPreferences.Response;
using UserPreferencesEntity = RoomixOS.Domain.Auth.Entities.UserPreference;

namespace RoomixOS.Application.Auth.UserPreferences.Extensions;

/// <summary>
/// Mapping extensions for UserPreferences entity to DTOs
/// Following RoomixOS standard for centralized mapping logic
/// </summary>
public static class UserPreferencesMappingExtensions
{
    /// <summary>
    /// Maps UserPreferences entity to UserPreferencesResponse DTO
    /// </summary>
    /// <param name="userPreferences">UserPreferences entity</param>
    /// <param name="defaultHotelName"></param>
    /// <returns>UserPreferencesResponse DTO</returns>
    public static UserPreferencesResponse ToResponse(
        this UserPreferencesEntity userPreferences, string? defaultHotelName)
    {
        return new UserPreferencesResponse
        {
            Id = userPreferences.Id,
            UserId = userPreferences.UserId,
            DefaultHotelId = userPreferences.DefaultHotelId,
            DefaultHotelName = defaultHotelName,
            Language = userPreferences.Language,
            Theme = userPreferences.Theme,
            CreatedAt = userPreferences.CreatedAt,
            UpdatedAt = userPreferences.UpdatedAt,
            TenantId = userPreferences.TenantId
        };
    }
}