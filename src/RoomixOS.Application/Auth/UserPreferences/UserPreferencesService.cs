using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Auth.UserPreferences.Extensions;
using RoomixOS.Application.Auth.UserPreferences.Request;
using RoomixOS.Application.Auth.UserPreferences.Response;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Common;

namespace RoomixOS.Application.Auth.UserPreferences;

/// <summary>
/// Service implementation for managing user preferences
/// Following RoomixOS standards with proper tenant isolation
/// </summary>
public class UserPreferencesService : IUserPreferencesService
{
    private readonly IAuthReadDbContext _readDbContext;
    private readonly IAuthWriteDbContext _writeDbContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IHotelService _hotelService; // Cross-module service injection

    public UserPreferencesService(
        IAuthReadDbContext readDbContext,
        IAuthWriteDbContext writeDbContext,
        ICurrentUserContext currentUserContext,
        IHotelService hotelService)
    {
        _readDbContext = readDbContext;
        _writeDbContext = writeDbContext;
        _currentUserContext = currentUserContext;
        _hotelService = hotelService;
    }

    /// <inheritdoc />
    public async Task<Result<UserPreferencesResponse>> GetUserPreferencesAsync(CancellationToken cancellationToken = default)
    {
        var userId = _currentUserContext.UserId;

        // Try to get existing preferences
        var preferences = await _readDbContext.UserPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        // Create default if none exist
        if (preferences == null)
        {
            var createdResult = await CreateDefaultPreferencesAsync(userId, cancellationToken);
            if (!createdResult.IsSuccess)
            {
                return Result<UserPreferencesResponse>.Failure("Failed to create default preferences");
            }

            return createdResult;
        }
        var defaultHotelName = string.Empty;
        if (preferences.DefaultHotelId.HasValue)
        {
            var hotel = await _hotelService.GetHotelAsync(preferences.DefaultHotelId.Value, cancellationToken);
            defaultHotelName = hotel.Value?.Name;
        }
        var result = preferences.ToResponse(defaultHotelName);
        return Result<UserPreferencesResponse>.Success(result);
    }

    /// <inheritdoc />
    public async Task<Result<UserPreferencesResponse>> UpdateUserPreferencesAsync(
        UpdateUserPreferencesRequest request,
        CancellationToken cancellationToken = default)
    {
        var userId = _currentUserContext.UserId;
        var tenantId = _currentUserContext.TenantId;
        var defaultHotelName = string.Empty;

        // Validate hotel exists if provided (cross-module validation)
        if (request.DefaultHotelId.HasValue)
        {
            var hotelResult = await _hotelService.GetHotelAsync(request.DefaultHotelId.Value, cancellationToken);
            if (!hotelResult.IsSuccess)
            {
                return Result<UserPreferencesResponse>.Failure("Hotel not found");
            }
            defaultHotelName = hotelResult.Value?.Name;
        }

        // Get existing preferences or create new
        var preferences = await _writeDbContext.UserPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        if (preferences == null)
        {
            // Create new preferences
            preferences = new UserPreference
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                TenantId = tenantId,
                DefaultHotelId = request.DefaultHotelId,
                Language = request.Language,
                Theme = request.Theme,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _writeDbContext.UserPreferences.Add(preferences);
        }
        else
        {
            // Update existing preferences
            preferences.DefaultHotelId = request.DefaultHotelId;
            preferences.Language = request.Language;
            preferences.Theme = request.Theme;
            preferences.UpdatedAt = DateTime.UtcNow;
        }

        await _writeDbContext.SaveChangesAsync(cancellationToken);

        var result = preferences.ToResponse(defaultHotelName);
        return Result<UserPreferencesResponse>.Success(result);
    }

    /// <summary>
    /// Creates default preferences for a user internally
    /// </summary>
    private async Task<Result<UserPreferencesResponse>> CreateDefaultPreferencesAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var tenantId = _currentUserContext.TenantId;

        // Create default preferences
        var preferences = new UserPreference
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TenantId = tenantId,
            DefaultHotelId = null, // No default hotel initially
            Language = UserPreferencesLanguagesConst.Default,
            Theme = UserPreferencesThemesConst.Default,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _writeDbContext.UserPreferences.Add(preferences);
        await _writeDbContext.SaveChangesAsync(cancellationToken);

        var result = preferences.ToResponse(string.Empty);
        return Result<UserPreferencesResponse>.Success(result);
    }

    /// <inheritdoc />
    public async Task<Result<UserPreferencesResponse>> SetDefaultHotelIdAsync(SetDefaultHotelIdRequest request, CancellationToken cancellationToken)
    {

        var userId = _currentUserContext.UserId;
        var tenantId = _currentUserContext.TenantId;

        // Validate hotel exists (cross-module validation)
        var hotelResult = await _hotelService.GetHotelAsync(request.DefaultHotelId, cancellationToken);
        if (!hotelResult.IsSuccess)
        {
            return Result<UserPreferencesResponse>.Failure("Hotel not found");
        }

        var preferences = await _writeDbContext.UserPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        if (preferences == null)
        {
            // Create new preferences with default hotel
            preferences = new UserPreference
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                TenantId = tenantId,
                DefaultHotelId = request.DefaultHotelId,
                Language = UserPreferencesLanguagesConst.Default,
                Theme = UserPreferencesThemesConst.Default,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _writeDbContext.UserPreferences.Add(preferences);
        }
        else
        {
            // Update existing preferences
            preferences.DefaultHotelId = request.DefaultHotelId;
            preferences.UpdatedAt = DateTime.UtcNow;
            preferences.UpdatedBy = userId;
        }

        await _writeDbContext.SaveChangesAsync(cancellationToken);

        var result = preferences.ToResponse(hotelResult.Value?.Name);
        return Result<UserPreferencesResponse>.Success(result);
    }
}