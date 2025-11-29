using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Api.Filters;
using RoomixOS.Application.Transport.DTOs.Admin;
using RoomixOS.Application.Transport.Interfaces;
using RoomixOS.Application.Transport.Requests.Admin;
using RoomixOS.Application.Transport.Responses;
using RoomixOS.Domain.Transport.Enums;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Transport;

/// <summary>
/// Controller for transport administration (drivers, managers)
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/transport/admin")]
[Authorize(Policy = "TransportServices")]
[ValidateHotelOwnership]
[Produces("application/json")]
public sealed class TransportAdminController : ControllerBase
{
    private readonly ITransportService _transportService;
    private readonly ILogger<TransportAdminController> _logger;

    public TransportAdminController(
        ITransportService transportService,
        ILogger<TransportAdminController> logger)
    {
        _transportService = transportService ?? throw new ArgumentNullException(nameof(transportService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get all transport requests (admin view with filters)
    /// </summary>
    [HttpGet("requests")]
    [RequirePermission("Transport", "ViewAll")]
    [ProducesResponseType(typeof(IEnumerable<TransportRequestResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<TransportRequestResponse>>> GetAllRequests(
        [FromRoute] Guid hotelId,
        [FromQuery] TransportStatus? status = null,
        [FromQuery] Guid? assignedToUserId = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting all transport requests for hotel {HotelId}", hotelId);

        var result = await _transportService.GetAllRequestsAsync(
            hotelId,
            status,
            assignedToUserId,
            cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get pending/unassigned transport requests
    /// </summary>
    [HttpGet("requests/pending")]
    [RequirePermission("Transport", "View")]
    [ProducesResponseType(typeof(IEnumerable<TransportRequestResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<TransportRequestResponse>>> GetPendingRequests(
        [FromRoute] Guid hotelId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting pending transport requests for hotel {HotelId}", hotelId);

        var result = await _transportService.GetPendingRequestsAsync(hotelId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get transport request details
    /// </summary>
    [HttpGet("requests/{requestId:guid}")]
    [RequirePermission("Transport", "View")]
    [ProducesResponseType(typeof(TransportRequestDetailsResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<TransportRequestDetailsResponse>> GetRequestDetails(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting transport request {RequestId} details", requestId);

        var result = await _transportService.GetRequestAsync(hotelId, requestId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get list of drivers available for assignment
    /// </summary>
    [HttpGet("requests/{requestId:guid}/assignable-drivers")]
    [RequirePermission("Transport", "ViewAll")]
    [ProducesResponseType(typeof(IEnumerable<AssignableDriverResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<IEnumerable<AssignableDriverResponse>>> GetAssignableDrivers(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting assignable drivers for request {RequestId}", requestId);

        var result = await _transportService.GetAssignableDriversAsync(
            hotelId,
            requestId,
            cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Assign a driver to a transport request (manager action)
    /// </summary>
    [HttpPost("requests/{requestId:guid}/assign")]
    [RequirePermission("Transport", "Assign")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> AssignDriver(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] AssignDriverRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Assigning driver to request {RequestId}", requestId);

        var result = await _transportService.AssignDriverAsync(
            hotelId,
            requestId,
            request.DriverUserId,
            cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Accept and self-assign a transport request (driver action)
    /// </summary>
    [HttpPost("requests/{requestId:guid}/accept")]
    [RequirePermission("Transport", "Accept")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> AcceptRequest(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Driver accepting request {RequestId}", requestId);

        var result = await _transportService.AcceptRequestAsync(hotelId, requestId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Update transport request status with additional details
    /// </summary>
    [HttpPut("requests/{requestId:guid}/status")]
    [RequirePermission("Transport", "UpdateStatus")]
    [ProducesResponseType(typeof(TransportRequestDetailsResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<TransportRequestDetailsResponse>> UpdateRequestStatus(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] UpdateTransportStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating status for request {RequestId}", requestId);

        var result = await _transportService.UpdateRequestStatusAsync(
            hotelId,
            requestId,
            request,
            cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Complete a transport request with detailed information
    /// </summary>
    [HttpPost("requests/{requestId:guid}/complete")]
    [RequirePermission("Transport", "Complete")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> CompleteRequest(
        [FromRoute] Guid hotelId,
        [FromRoute] Guid requestId,
        [FromBody] CompleteTransportRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Completing transport request {RequestId}", requestId);

        var result = await _transportService.CompleteRequestAsync(
            hotelId,
            requestId,
            request,
            cancellationToken);

        return result.ToActionResult();
    }
}
