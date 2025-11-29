using RoomixOS.Application.Common;
using RoomixOS.Application.Spa.Request;
using RoomixOS.Application.Spa.Response;

namespace RoomixOS.Application.Spa.Interfaces;

/// <summary>
/// Service for managing Spa capacity and settings
/// </summary>
public interface ISpaCapacityService
{
    Task<Result<SpaDayCapacityDto>> GetDayCapacityAsync(Guid hotelId, DateOnly date, CancellationToken ct = default);
    Task<Result<SpaDayCapacityDto>> UpsertDayCapacityAsync(Guid hotelId, DateOnly date, int? maxTherapists, bool? isClosed, CancellationToken ct = default);
    Task<Result> DeleteDayCapacityAsync(Guid hotelId, DateOnly date, CancellationToken ct = default);
    
    /// <summary>
    /// Gets all Spa settings for a hotel. Returns defaults if not configured.
    /// </summary>
    Task<Result<SpaSettingsDto>> GetSpaSettingsAsync(Guid hotelId, CancellationToken ct = default);
    
    /// <summary>
    /// Updates Spa settings for a hotel. Only provided fields are updated (partial update).
    /// </summary>
    Task<Result<SpaSettingsDto>> UpdateSpaSettingsAsync(Guid hotelId, UpdateSpaSettingsRequest request, CancellationToken ct = default);
}

