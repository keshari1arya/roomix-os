using RoomixOS.Application.Auth.UserPreferences.Request;
using RoomixOS.Application.Auth.UserPreferences.Response;
using RoomixOS.Application.Common;

namespace RoomixOS.Application.Auth.UserPreferences;

/// <summary>
/// Service interface for managing user preferences
/// Following RoomixOS standards for application services
/// </summary>
public interface IUserPreferencesService
{
    /// <summary>
    /// Gets current user's preferences
    /// Creates default preferences if none exist
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>User preferences response</returns>
    Task<Result<UserPreferencesResponse>> GetUserPreferencesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates current user's preferences
    /// Validates hotel existence via cross-module service call
    /// </summary>
    /// <param name="request">Update preferences request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated user preferences response</returns>
    Task<Result<UserPreferencesResponse>> UpdateUserPreferencesAsync(
        UpdateUserPreferencesRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets or updates the user's default hotel ID
    /// Validates hotel existence via cross-module service call
    /// </summary>
    /// <param name="request">Set default hotel ID request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated user preferences response</returns>
    Task<Result<UserPreferencesResponse>> SetDefaultHotelIdAsync(SetDefaultHotelIdRequest request, CancellationToken cancellationToken);
}