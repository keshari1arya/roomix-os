using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Infrastructure.Authorization;

namespace RoomixOS.Api.Controllers.Hotels;

/// <summary>
/// Controller for managing QR codes in hotels
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/qr-codes")]
[Authorize]
[Tags("Hotels QR Codes")]
public class QRCodeController : ControllerBase
{
    private readonly IQRCodeService _qrCodeService;

    public QRCodeController(IQRCodeService qrCodeService)
    {
        _qrCodeService = qrCodeService;
    }

    /// <summary>
    /// Generate QR code for a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="roomNumber">Room number for display</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>QR code information</returns>
    [HttpPost("rooms/{roomId}")]
    [RequirePermission("Hotels", "Update")]
    [ProducesResponseType(typeof(QRCodeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<QRCodeResponse>> GenerateQRCode(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid roomId,
        [FromQuery] string roomNumber,
        CancellationToken cancellationToken = default)
    {
        var result = await _qrCodeService.GenerateQRCodeAsync(hotelId, roomId, roomNumber, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get QR code for a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>QR code information</returns>
    [HttpGet("rooms/{roomId}")]
    [RequirePermission("Hotels", "View")]
    [ProducesResponseType(typeof(QRCodeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<QRCodeResponse>> GetQRCode(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid roomId,
        CancellationToken cancellationToken = default)
    {
        var result = await _qrCodeService.GetQRCodeAsync(hotelId, roomId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Activate a pending QR code for a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Activated QR code information</returns>
    [HttpPost("rooms/{roomId}/activate")]
    [RequirePermission("Hotels", "Update")]
    [ProducesResponseType(typeof(QRCodeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<QRCodeResponse>> ActivateQRCode(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid roomId,
        CancellationToken cancellationToken = default)
    {
        var result = await _qrCodeService.ActivateQRCodeAsync(hotelId, roomId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Regenerate QR code for a room (when damaged or compromised)
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="request">Regeneration request with reason</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>New QR code information</returns>
    [HttpPost("rooms/{roomId}/regenerate")]
    [RequirePermission("Hotels", "Update")]
    [ProducesResponseType(typeof(QRCodeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<QRCodeResponse>> RegenerateQRCode(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid roomId,
        [FromBody] QRCodeRequest request,
        CancellationToken cancellationToken = default)
    {
        // Set the IDs from the route parameters
        request.HotelId = hotelId;
        request.RoomId = roomId;

        var result = await _qrCodeService.RegenerateQRCodeAsync(hotelId, roomId, request.Reason ?? "Manager requested", cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Print/reprint QR code for a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>QR code information for printing</returns>
    [HttpPost("rooms/{roomId}/print")]
    [RequirePermission("Hotels", "Update")]
    [ProducesResponseType(typeof(QRCodeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<QRCodeResponse>> PrintQRCode(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid roomId,
        CancellationToken cancellationToken = default)
    {
        var result = await _qrCodeService.PrintQRCodeAsync(hotelId, roomId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Disable QR code for a room
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="roomId">Room ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpDelete("rooms/{roomId}")]
    [RequirePermission("Hotels", "Update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DisableQRCode(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid roomId,
        CancellationToken cancellationToken = default)
    {
        var result = await _qrCodeService.DisableQRCodeAsync(hotelId, roomId, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Bulk generate QR codes for all or selected rooms.
    /// </summary>
    [HttpPost("bulk/generate")]
    [RequirePermission("Hotels", "Update")]
    [ProducesResponseType(typeof(BulkQRCodeOperationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BulkQRCodeOperationResponse>> BulkGenerateQRCodes(
        [FromRoute] Guid hotelId,
        [FromBody] BulkQRCodeRequest? request,
        CancellationToken cancellationToken = default)
    {
        var payload = request ?? new BulkQRCodeRequest();
        var result = await _qrCodeService.BulkGenerateQRCodesAsync(hotelId, payload, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Bulk regenerate QR codes for rooms that already have QR access.
    /// </summary>
    [HttpPost("bulk/regenerate")]
    [RequirePermission("Hotels", "Update")]
    [ProducesResponseType(typeof(BulkQRCodeOperationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BulkQRCodeOperationResponse>> BulkRegenerateQRCodes(
        [FromRoute] Guid hotelId,
        [FromBody] BulkQRCodeRequest? request,
        CancellationToken cancellationToken = default)
    {
        var payload = request ?? new BulkQRCodeRequest();
        var result = await _qrCodeService.BulkRegenerateQRCodesAsync(hotelId, payload, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Bulk revoke QR codes for rooms that currently have QR access.
    /// </summary>
    [HttpPost("bulk/revoke")]
    [RequirePermission("Hotels", "Update")]
    [ProducesResponseType(typeof(BulkQRCodeOperationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BulkQRCodeOperationResponse>> BulkRevokeQRCodes(
        [FromRoute] Guid hotelId,
        [FromBody] BulkQRCodeRequest? request,
        CancellationToken cancellationToken = default)
    {
        var payload = request ?? new BulkQRCodeRequest();
        var result = await _qrCodeService.BulkRevokeQRCodesAsync(hotelId, payload, cancellationToken);
        return result.ToActionResult();
    }
}
