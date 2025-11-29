using RoomixOS.Application.Common;

namespace RoomixOS.Application.Common.Interfaces;

/// <summary>
/// Service for validating hotel ownership and existence
/// </summary>
public interface IHotelValidationService
{
    /// <summary>
    /// Validates that a hotel exists and belongs to the current tenant
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result indicating success or failure</returns>
    Task<Result> ValidateHotelOwnershipAsync(Guid hotelId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates that a hotel exists and belongs to a specific tenant
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result indicating success or failure</returns>
    Task<Result> ValidateHotelOwnershipAsync(Guid hotelId, Guid tenantId, CancellationToken cancellationToken = default);
}

