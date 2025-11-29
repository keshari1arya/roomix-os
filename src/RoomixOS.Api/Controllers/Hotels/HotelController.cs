using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Request;
using RoomixOS.Application.Hotels.Response;
using RoomixOS.Api.Extensions;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Hotels;

/// <summary>
/// Controller for hotel management operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public sealed class HotelController : ControllerBase
{
    private readonly IHotelService _hotelService;
    private readonly ILogger<HotelController> _logger;

    public HotelController(IHotelService hotelService, ILogger<HotelController> logger)
    {
        _hotelService = hotelService ?? throw new ArgumentNullException(nameof(hotelService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Create a new hotel
    /// </summary>
    /// <param name="request">Hotel creation details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created hotel information</returns>
    /// <response code="201">Hotel created successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="409">Hotel code already exists</response>
    /// <response code="500">Internal server error</response>
    [HttpPost]
    [RequirePermission("Hotels", "Create")]
    [ProducesResponseType(typeof(HotelResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Conflict)]
    public async Task<ActionResult<HotelResponse>> CreateAsync(
        [FromBody] CreateHotelRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Received hotel creation request for code: {Code}", request.Code);

        var result = await _hotelService.CreateHotelAsync(request, cancellationToken);

        if (result.IsSuccess)
        {
            var locationPath = Request?.Path.ToString() ?? string.Empty;
            return Created($"{locationPath}/{result.Value!.Id}", result.Value);
        }

        return result.ToActionResult();
    }

    /// <summary>
    /// Get hotel details
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Hotel information</returns>
    /// <response code="200">Hotel found</response>
    /// <response code="404">Hotel not found</response>
    /// <response code="500">Internal server error</response>
    [HttpGet("{hotelId:guid}")]
    [RequirePermission("Hotels", "View")]
    [ProducesResponseType(typeof(HotelResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<HotelResponse>> GetAsync(
        [FromRoute] Guid hotelId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting hotel: {HotelId}", hotelId);

        var result = await _hotelService.GetHotelAsync(hotelId, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Get all hotels for the current tenant
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10, max: 100)</param>
    /// <param name="search">Search term for filtering hotels</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of hotels</returns>
    /// <response code="200">Hotels retrieved successfully</response>
    /// <response code="400">Invalid pagination parameters</response>
    /// <response code="500">Internal server error</response>
    [HttpGet]
    [RequirePermission("Hotels", "View")]
    [ProducesResponseType(typeof(IEnumerable<HotelResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    public async Task<ActionResult<IEnumerable<HotelResponse>>> GetAllAsync(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting hotels - Page: {Page}, PageSize: {PageSize}, Search: {Search}", page, pageSize, search);

        var result = await _hotelService.GetHotelsAsync(page, pageSize, search, cancellationToken);

        return result.ToActionResult();
    }

    /// <summary>
    /// Update hotel information
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="request">Update request data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated hotel information</returns>
    /// <response code="200">Hotel updated successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Hotel not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPut("{hotelId:guid}")]
    [RequirePermission("Hotels", "Update")]
    [ProducesResponseType(typeof(HotelResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<HotelResponse>> UpdateAsync(
        [FromRoute] Guid hotelId,
        [FromBody] UpdateHotelRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating hotel: {HotelId}", hotelId);

        var result = await _hotelService.UpdateHotelAsync(hotelId, request, cancellationToken);



        return result.ToActionResult();
    }

    /// <summary>
    /// Activate hotel
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Activated hotel information</returns>
    /// <response code="200">Hotel activated successfully</response>
    /// <response code="404">Hotel not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("{hotelId:guid}/activate")]
    [RequirePermission("Hotels", "Update")]
    [ProducesResponseType(typeof(HotelResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<HotelResponse>> ActivateAsync(
        [FromRoute] Guid hotelId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Activating hotel: {HotelId}", hotelId);

        var result = await _hotelService.ActivateHotelAsync(hotelId, cancellationToken);



        return result.ToActionResult();
    }

    /// <summary>
    /// Deactivate hotel
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="reason">Deactivation reason</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Deactivated hotel information</returns>
    /// <response code="200">Hotel deactivated successfully</response>
    /// <response code="404">Hotel not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("{hotelId:guid}/deactivate")]
    [RequirePermission("Hotels", "Update")]
    [ProducesResponseType(typeof(HotelResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<HotelResponse>> DeactivateAsync(
        [FromRoute] Guid hotelId,
        [FromQuery] string reason = "Administrative action",
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deactivating hotel: {HotelId}, Reason: {Reason}", hotelId, reason);

        var result = await _hotelService.DeactivateHotelAsync(hotelId, reason, cancellationToken);



        return result.ToActionResult();
    }

    /// <summary>
    /// Delete hotel (soft delete)
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Deletion status</returns>
    /// <response code="204">Hotel deleted successfully</response>
    /// <response code="404">Hotel not found</response>
    /// <response code="500">Internal server error</response>
    [HttpDelete("{hotelId:guid}")]
    [RequirePermission("Hotels", "Delete")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult> DeleteAsync(
        [FromRoute] Guid hotelId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting hotel: {HotelId}", hotelId);

        var result = await _hotelService.DeleteHotelAsync(hotelId, cancellationToken);



        return result.ToActionResult();
    }

    /// <summary>
    /// Get hotel statistics
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Hotel statistics</returns>
    /// <response code="200">Statistics retrieved successfully</response>
    /// <response code="404">Hotel not found</response>
    /// <response code="500">Internal server error</response>
    [HttpGet("{hotelId:guid}/stats")]
    [RequirePermission("Hotels", "View")]
    [ProducesResponseType(typeof(HotelStatsResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<HotelStatsResponse>> GetStatsAsync(
        [FromRoute] Guid hotelId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting hotel statistics: {HotelId}", hotelId);

        var result = await _hotelService.GetHotelStatsAsync(hotelId, cancellationToken);



        return result.ToActionResult();
    }
}
