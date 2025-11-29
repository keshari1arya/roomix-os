using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Application.Common;

namespace RoomixOS.Application.Hotels.Interfaces;

/// <summary>
/// Service interface for hotel management operations
/// </summary>
public interface IHotelService
{
    /// <summary>
    /// Creates a new hotel within the tenant
    /// </summary>
    Task<Result<HotelResponse>> CreateHotelAsync(CreateHotelRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a hotel by ID
    /// </summary>
    Task<Result<HotelResponse>> GetHotelAsync(Guid hotelId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all hotels for the current tenant
    /// </summary>
    Task<Result<IEnumerable<HotelResponse>>> GetHotelsAsync(int page = 1, int pageSize = 10, string? search = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing hotel
    /// </summary>
    Task<Result<HotelResponse>> UpdateHotelAsync(Guid hotelId, UpdateHotelRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Activates a hotel
    /// </summary>
    Task<Result<HotelResponse>> ActivateHotelAsync(Guid hotelId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deactivates a hotel
    /// </summary>
    Task<Result<HotelResponse>> DeactivateHotelAsync(Guid hotelId, string reason, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft deletes a hotel
    /// </summary>
    Task<Result> DeleteHotelAsync(Guid hotelId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets hotel statistics
    /// </summary>
    Task<Result<HotelStatsResponse>> GetHotelStatsAsync(Guid hotelId, CancellationToken cancellationToken = default);
}
