using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Spa.Interfaces;
using RoomixOS.Application.Spa.Request;
using RoomixOS.Application.Spa.Response;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Spa;

/// <summary>
/// Admin operations for spa treatments management
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/spa/admin/treatments")]
[Authorize(Policy = "SpaServices")]
[Produces("application/json")]
public sealed class SpaTreatmentsController : ControllerBase
{
    private readonly ISpaTreatmentService _treatmentService;
    private readonly ILogger<SpaTreatmentsController> _logger;

    public SpaTreatmentsController(ISpaTreatmentService treatmentService, ILogger<SpaTreatmentsController> logger)
    {
        _treatmentService = treatmentService ?? throw new ArgumentNullException(nameof(treatmentService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get all spa treatments
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>List of treatments</returns>
    /// <response code="200">Treatments retrieved successfully</response>
    /// <response code="404">Hotel not found</response>
    /// <response code="500">Internal server error</response>
    [HttpGet]
    [RequirePermission("Spa", "View")]
    [ProducesResponseType(typeof(IReadOnlyList<TreatmentResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<TreatmentResponse>>> GetTreatmentsAsync([FromRoute] Guid hotelId, CancellationToken ct)
    {
        _logger.LogInformation("Getting all spa treatments for hotel {HotelId}", hotelId);

        var result = await _treatmentService.GetTreatmentsAsync(hotelId, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Create a new spa treatment
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="request">Treatment creation details</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Created treatment</returns>
    /// <response code="201">Treatment created successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Hotel not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost]
    [RequirePermission("Spa", "Create")]
    [ProducesResponseType(typeof(TreatmentResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<TreatmentResponse>> CreateTreatmentAsync([FromRoute] Guid hotelId, [FromBody] CreateTreatmentRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Creating spa treatment: {TreatmentName} for hotel {HotelId}", request.Name, hotelId);

        // Set the hotel ID from the route parameter
        request = request with { HotelId = hotelId };

        var result = await _treatmentService.CreateTreatmentAsync(hotelId, request, ct);


        return result.ToActionResult();
    }

    /// <summary>
    /// Get a specific treatment by ID
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="id">Treatment ID</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Treatment details</returns>
    /// <response code="200">Treatment found</response>
    /// <response code="404">Hotel or treatment not found</response>
    [HttpGet("{id:guid}")]
    [RequirePermission("Spa", "View")]
    [ProducesResponseType(typeof(TreatmentResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<TreatmentResponse>> GetTreatmentAsync([FromRoute] Guid hotelId, [FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _treatmentService.GetTreatmentAsync(hotelId, id, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Update an existing treatment
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="id">Treatment ID</param>
    /// <param name="request">Treatment update details</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Updated treatment</returns>
    /// <response code="200">Treatment updated successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Hotel or treatment not found</response>
    [HttpPut("{id:guid}")]
    [RequirePermission("Spa", "Update")]
    [ProducesResponseType(typeof(TreatmentResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<TreatmentResponse>> UpdateTreatmentAsync([FromRoute] Guid hotelId, [FromRoute] Guid id, [FromBody] UpdateTreatmentRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Updating spa treatment: {TreatmentId} for hotel {HotelId}", id, hotelId);

        var result = await _treatmentService.UpdateTreatmentAsync(hotelId, id, request, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Delete a treatment (soft delete)
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="id">Treatment ID</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Success status</returns>
    /// <response code="204">Treatment deleted successfully</response>
    /// <response code="404">Hotel or treatment not found</response>
    [HttpDelete("{id:guid}")]
    [RequirePermission("Spa", "Delete")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult> DeleteTreatmentAsync([FromRoute] Guid hotelId, [FromRoute] Guid id, CancellationToken ct)
    {
        _logger.LogInformation("Deleting spa treatment: {TreatmentId} for hotel {HotelId}", id, hotelId);

        var result = await _treatmentService.DeleteTreatmentAsync(hotelId, id, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Create a treatment variant
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="treatmentId">Treatment ID</param>
    /// <param name="request">Variant creation details</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Created variant</returns>
    /// <response code="201">Variant created successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Hotel or treatment not found</response>
    [HttpPost("{treatmentId:guid}/variants")]
    [RequirePermission("Spa", "Create")]
    [ProducesResponseType(typeof(TreatmentVariantResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<TreatmentVariantResponse>> CreateTreatmentVariantAsync([FromRoute] Guid hotelId, [FromRoute] Guid treatmentId, [FromBody] CreateTreatmentVariantRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Creating variant for treatment: {TreatmentId} in hotel {HotelId}", treatmentId, hotelId);

        var result = await _treatmentService.CreateTreatmentVariantAsync(hotelId, treatmentId, request, ct);

        return result.ToActionResult();
    }


    /// <summary>
    /// Update a treatment variant
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="treatmentId">Treatment ID</param>
    /// <param name="variantId">Variant ID</param>
    /// <param name="request">Variant update details</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Updated variant</returns>
    /// <response code="200">Variant updated successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Hotel, treatment, or variant not found</response>
    [HttpPut("{treatmentId:guid}/variants/{variantId:guid}")]
    [RequirePermission("Spa", "Update")]
    [ProducesResponseType(typeof(TreatmentVariantResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<TreatmentVariantResponse>> UpdateTreatmentVariantAsync([FromRoute] Guid hotelId, [FromRoute] Guid treatmentId, [FromRoute] Guid variantId, [FromBody] UpdateTreatmentVariantRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Updating variant {VariantId} for treatment: {TreatmentId} in hotel {HotelId}", variantId, treatmentId, hotelId);

        var result = await _treatmentService.UpdateTreatmentVariantAsync(hotelId, treatmentId, variantId, request, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Delete a treatment variant
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="treatmentId">Treatment ID</param>
    /// <param name="variantId">Variant ID</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Success status</returns>
    /// <response code="200">Variant deleted successfully</response>
    /// <response code="404">Hotel, treatment, or variant not found</response>
    [HttpDelete("{treatmentId:guid}/variants/{variantId:guid}")]
    [RequirePermission("Spa", "Delete")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> DeleteTreatmentVariantAsync([FromRoute] Guid hotelId, [FromRoute] Guid treatmentId, [FromRoute] Guid variantId, CancellationToken ct)
    {
        _logger.LogInformation("Deleting variant {VariantId} for treatment: {TreatmentId} in hotel {HotelId}", variantId, treatmentId, hotelId);

        var result = await _treatmentService.DeleteTreatmentVariantAsync(hotelId, treatmentId, variantId, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Update treatment images
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="id">Treatment ID</param>
    /// <param name="request">Image asset IDs</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Updated treatment</returns>
    /// <response code="200">Treatment images updated</response>
    /// <response code="400">Invalid request</response>
    /// <response code="404">Hotel or treatment not found</response>
    [HttpPut("{id:guid}/images")]
    [RequirePermission("Spa", "Update")]
    [ProducesResponseType(typeof(TreatmentResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<TreatmentResponse>> UpdateTreatmentImagesAsync([FromRoute] Guid hotelId, [FromRoute] Guid id, [FromBody] UpdateTreatmentImagesRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Updating images for treatment: {TreatmentId} in hotel {HotelId}", id, hotelId);

        var result = await _treatmentService.UpdateTreatmentImagesAsync(hotelId, id, request, ct);
        return result.ToActionResult();
    }
}
