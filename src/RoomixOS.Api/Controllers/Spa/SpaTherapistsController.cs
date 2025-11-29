using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Api.Filters;
using RoomixOS.Application.Spa.Interfaces;
using RoomixOS.Application.Spa.Request;
using RoomixOS.Application.Spa.Response;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Spa;

/// <summary>
/// Admin operations for spa therapists management
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId}/spa/admin/therapists")]
[Authorize(Policy = "SpaServices")]
[ValidateHotelOwnership]
[Produces("application/json")]
public sealed class SpaTherapistsController : ControllerBase
{
    private readonly ISpaTherapistService _therapistService;
    private readonly ILogger<SpaTherapistsController> _logger;

    public SpaTherapistsController(ISpaTherapistService therapistService, ILogger<SpaTherapistsController> logger)
    {
        _therapistService = therapistService ?? throw new ArgumentNullException(nameof(therapistService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Check if an email has a user and therapist record for the hotel
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="email">Email address to check</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Email and therapist status</returns>
    /// <response code="200">Check completed successfully</response>
    /// <response code="400">Invalid email</response>
    /// <response code="404">Hotel not found</response>
    [HttpGet("check-email")]
    [RequirePermission("Spa", "View")]
    [ProducesResponseType(typeof(CheckEmailForTherapistResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<CheckEmailForTherapistResponse>> CheckEmailForTherapistAsync(Guid hotelId, [FromQuery] string email, CancellationToken ct)
    {
        _logger.LogInformation("Checking email for therapist: {Email} in hotel {HotelId}", email, hotelId);

        var result = await _therapistService.CheckEmailForTherapistAsync(hotelId, email, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Create a new spa therapist
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="request">Therapist creation details</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Created therapist</returns>
    /// <response code="201">Therapist created successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Hotel not found</response>
    /// <response code="409">Therapist record already exists</response>
    /// <response code="500">Internal server error</response>
    [HttpPost]
    [RequirePermission("Spa", "Create")]
    [ProducesResponseType(typeof(TherapistResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<TherapistResponse>> CreateTherapistAsync(Guid hotelId, [FromBody] CreateTherapistRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Creating spa therapist: {FirstName} {LastName} for hotel {HotelId}", request.FirstName, request.LastName, hotelId);

        // Set the hotel ID from the route parameter
        request = request with { HotelId = hotelId };

        var result = await _therapistService.CreateTherapistAsync(hotelId, request, ct);

        return result.ToActionResult();
    }


    /// <summary>
    /// Update an existing therapist
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="id">Therapist ID</param>
    /// <param name="request">Therapist update details</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Updated therapist</returns>
    /// <response code="200">Therapist updated successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Hotel or therapist not found</response>
    [HttpPut("{id:guid}")]
    [RequirePermission("Spa", "Update")]
    [ProducesResponseType(typeof(TherapistResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<TherapistResponse>> UpdateTherapistAsync(Guid hotelId, [FromRoute] Guid id, [FromBody] UpdateTherapistRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Updating spa therapist: {TherapistId} for hotel {HotelId}", id, hotelId);

        var result = await _therapistService.UpdateTherapistAsync(hotelId, id, request, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Delete a therapist (soft delete)
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="id">Therapist ID</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Success status</returns>
    /// <response code="200">Therapist deleted successfully</response>
    /// <response code="404">Hotel or therapist not found</response>
    [HttpDelete("{id:guid}")]
    [RequirePermission("Spa", "Delete")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> DeleteTherapistAsync(Guid hotelId, [FromRoute] Guid id, CancellationToken ct)
    {
        _logger.LogInformation("Deleting spa therapist: {TherapistId} for hotel {HotelId}", id, hotelId);

        var result = await _therapistService.DeleteTherapistAsync(hotelId, id, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get all therapists with optional filtering
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="isActive">Filter by active status</param>
    /// <param name="specialization">Filter by specialization</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>List of therapists</returns>
    /// <response code="200">Therapists retrieved</response>
    /// <response code="404">Hotel not found</response>
    [HttpGet]
    [RequirePermission("Spa", "View")]
    [ProducesResponseType(typeof(IReadOnlyList<TherapistResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<IReadOnlyList<TherapistResponse>>> GetTherapistsAsync(Guid hotelId, [FromQuery] bool? isActive = null, [FromQuery] int? specialization = null, CancellationToken ct = default)
    {
        var result = await _therapistService.GetTherapistsAdminAsync(hotelId, isActive, specialization, ct);
        return result.ToActionResult();
    }
}
