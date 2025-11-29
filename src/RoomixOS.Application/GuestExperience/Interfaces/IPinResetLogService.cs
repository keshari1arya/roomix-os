using RoomixOS.Application.Common;
using RoomixOS.Application.GuestExperience.Request;
using RoomixOS.Application.GuestExperience.Response;

namespace RoomixOS.Application.GuestExperience.Interfaces;

/// <summary>
/// Service for logging and querying PIN reset operations
/// </summary>
public interface IPinResetLogService
{
    /// <summary>
    /// Logs a PIN reset operation
    /// </summary>
    /// <param name="entry">Log entry data</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Result indicating success or failure</returns>
    Task<Result> LogPinResetAsync(PinResetLogEntry entry, CancellationToken ct = default);

    /// <summary>
    /// Gets PIN reset logs with filters and pagination
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="request">Query request with filters and pagination</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Paginated list of PIN reset logs</returns>
    Task<Result<PagedPinResetLogResponse>> GetPinResetLogsAsync(Guid hotelId, GetPinResetLogsRequest request, CancellationToken ct = default);
}

