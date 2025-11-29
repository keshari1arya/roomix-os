using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Api.Filters;
using RoomixOS.Application.Transport.Interfaces;
using RoomixOS.Application.Transport.Requests;
using RoomixOS.Application.Transport.Responses;
using RoomixOS.Domain.Transport.Enums;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Transport;

/// <summary>
/// Controller for transport guest-facing operations
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/transport")]
[Authorize(Policy = "TransportServices")]
[ValidateHotelOwnership]
[Produces("application/json")]
public sealed class TransportController : ControllerBase
{
    private readonly ITransportService _transportService;
    private readonly ILogger<TransportController> _logger;

    public TransportController(
        ITransportService transportService,
        ILogger<TransportController> logger)
    {
        _transportService = transportService ?? throw new ArgumentNullException(nameof(transportService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Create a transport booking
    /// </summary>
    [HttpPost("requests")]
    [RequirePermission("Transport", "Create")]
    [ProducesResponseType(typeof(TransportRequestDetailsResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult<TransportRequestDetailsResponse>> CreateRequest(
        [FromRoute] Guid hotelId,
        [FromBody] CreateTransportRequestRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating transport request for hotel {HotelId}, type {TransportType}",
            hotelId, request.TransportType);

        var result = await _transportService.CreateRequestAsync(hotelId, request, cancellationToken);

        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetRequest), new { hotelId, requestId = result.Value!.Id }, result.Value);
        }

        return result.ToActionResult();
    }

    /// <summary>
    /// Get a specific transport request with full details
    /// </summary>
    [HttpGet("requests/{requestId:guid}")]
    [RequirePermission("Transport", "View")]
    [ProducesResponseType(typeof(TransportRequestDetailsResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<TransportRequestDetailsResponse>> GetRequest(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting transport request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var result = await _transportService.GetRequestAsync(hotelId, requestId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get all transport requests for the current guest
    /// </summary>
    [HttpGet("requests")]
    [RequirePermission("Transport", "View")]
    [ProducesResponseType(typeof(IEnumerable<TransportRequestResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<TransportRequestResponse>>> GetMyRequests(
        [FromRoute] Guid hotelId,
        [FromQuery] TransportStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting transport requests for hotel {HotelId}", hotelId);

        var result = await _transportService.GetMyRequestsAsync(hotelId, status, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Cancel a pending transport request
    /// </summary>
    [HttpPost("requests/{requestId:guid}/cancel")]
    [RequirePermission("Transport", "Cancel")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult> CancelRequest(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] CancelTransportRequestRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Canceling transport request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var result = await _transportService.CancelRequestForGuestAsync(hotelId, requestId, request.Reason, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Submit feedback for a completed transport request
    /// </summary>
    [HttpPost("requests/{requestId:guid}/feedback")]
    [RequirePermission("Transport", "Feedback")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult> SubmitFeedback(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] SubmitTransportFeedbackRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Submitting feedback for transport request {RequestId} in hotel {HotelId}", requestId, hotelId);

        var result = await _transportService.SubmitFeedbackForGuestAsync(hotelId, requestId, request.Rating, request.Comments, cancellationToken);

        return result.ToActionResult();
    }
}
