using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Api.Filters;
using RoomixOS.Application.Laundry.Interfaces;
using RoomixOS.Application.Laundry.Request;
using RoomixOS.Application.Laundry.Response;
using RoomixOS.Domain.Laundry.Enums;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Laundry;

/// <summary>
/// Controller for laundry guest-facing operations
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/laundry")]
[Authorize(Policy = "LaundryServices")]
[ValidateHotelOwnership]
[Produces("application/json")]
public sealed class LaundryController : ControllerBase
{
    private readonly ILaundryService _laundryService;
    private readonly ILogger<LaundryController> _logger;

    public LaundryController(
        ILaundryService laundryService,
        ILogger<LaundryController> logger)
    {
        _laundryService = laundryService ?? throw new ArgumentNullException(nameof(laundryService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Create a new laundry request
    /// </summary>
    [HttpPost("requests")]
    [RequirePermission("Laundry", "Create")]
    [ProducesResponseType(typeof(LaundryRequestDetailsResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult<LaundryRequestDetailsResponse>> CreateRequest(
        [FromRoute] Guid hotelId,
        [FromBody] CreateLaundryRequestRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating laundry request for room {RoomId} in hotel {HotelId}", request.RoomId, hotelId);

        var result = await _laundryService.CreateLaundryRequestAsync(hotelId, request, cancellationToken);

        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetRequest), new { hotelId, requestId = result.Value!.Id }, result.Value);
        }

        return result.ToActionResult();
    }

    /// <summary>
    /// Get a specific laundry request with full details
    /// </summary>
    [HttpGet("requests/{requestId:guid}")]
    [RequirePermission("Laundry", "View")]
    [ProducesResponseType(typeof(LaundryRequestDetailsResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<LaundryRequestDetailsResponse>> GetRequest(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting laundry request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var result = await _laundryService.GetLaundryRequestAsync(hotelId, requestId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get all laundry requests for the current guest/room
    /// </summary>
    [HttpGet("requests")]
    [RequirePermission("Laundry", "View")]
    [ProducesResponseType(typeof(IEnumerable<LaundryRequestResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<LaundryRequestResponse>>> GetMyRequests(
        [FromRoute] Guid hotelId,
        [FromQuery] LaundryRequestStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting laundry requests for hotel {HotelId}", hotelId);

        var result = await _laundryService.GetMyLaundryRequestsAsync(hotelId, status, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Cancel a pending laundry request
    /// </summary>
    [HttpPost("requests/{requestId:guid}/cancel")]
    [RequirePermission("Laundry", "Cancel")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult> CancelRequest(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] CancelLaundryRequestRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Canceling request {RequestId} for hotel {HotelId}", requestId, hotelId);

        var result = await _laundryService.CancelLaundryRequestAsync(hotelId, requestId, request.Reason, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Add a photo to a laundry item
    /// </summary>
    [HttpPost("requests/{requestId:guid}/items/{itemId:guid}/photo")]
    [RequirePermission("Laundry", "Update")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult> AddItemPhoto(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromRoute] Guid itemId,
        [FromBody] AddItemPhotoRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Adding photo to item {ItemId} in request {RequestId}", itemId, requestId);

        var result = await _laundryService.AddItemPhotoAsync(hotelId, requestId, itemId, request, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Confirm delivery with guest signature
    /// </summary>
    [HttpPost("requests/{requestId:guid}/confirm-delivery")]
    [RequirePermission("Laundry", "ConfirmDelivery")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult> ConfirmDelivery(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] ConfirmDeliveryRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Confirming delivery for request {RequestId} in hotel {HotelId}", requestId, hotelId);

        var result = await _laundryService.ConfirmDeliveryAsync(hotelId, requestId, request, cancellationToken);

        return result.ToActionResult();
    }
}

