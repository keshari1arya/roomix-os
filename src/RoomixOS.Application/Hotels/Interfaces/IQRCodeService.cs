using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Application.Common;

namespace RoomixOS.Application.Hotels.Interfaces;

/// <summary>
/// Service interface for QR code management operations
/// </summary>
public interface IQRCodeService
{
    /// <summary>
    /// Generates a QR code for a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="roomNumber">Room number</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>QR code response</returns>
    Task<Result<QRCodeResponse>> GenerateQRCodeAsync(Guid hotelId, Guid roomId, string roomNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets an existing QR code for a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>QR code response</returns>
    Task<Result<QRCodeResponse>> GetQRCodeAsync(Guid hotelId, Guid roomId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Activates a QR code for a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>QR code response</returns>
    Task<Result<QRCodeResponse>> ActivateQRCodeAsync(Guid hotelId, Guid roomId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Regenerates a QR code for a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="reason">Reason for regeneration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>QR code response</returns>
    Task<Result<QRCodeResponse>> RegenerateQRCodeAsync(Guid hotelId, Guid roomId, string reason, CancellationToken cancellationToken = default);

    /// <summary>
    /// Records a QR code print event
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>QR code response</returns>
    Task<Result<QRCodeResponse>> PrintQRCodeAsync(Guid hotelId, Guid roomId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Disables a QR code for a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success result</returns>
    Task<Result> DisableQRCodeAsync(Guid hotelId, Guid roomId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Bulk generate QR codes for all or selected rooms.
    /// </summary>
    Task<Result<BulkQRCodeOperationResponse>> BulkGenerateQRCodesAsync(Guid hotelId, BulkQRCodeRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Bulk regenerate QR codes for existing rooms.
    /// </summary>
    Task<Result<BulkQRCodeOperationResponse>> BulkRegenerateQRCodesAsync(Guid hotelId, BulkQRCodeRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Bulk revoke QR codes for existing rooms.
    /// </summary>
    Task<Result<BulkQRCodeOperationResponse>> BulkRevokeQRCodesAsync(Guid hotelId, BulkQRCodeRequest request, CancellationToken cancellationToken = default);
}

