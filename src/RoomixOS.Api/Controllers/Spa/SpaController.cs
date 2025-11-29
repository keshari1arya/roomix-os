using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Api.Filters;
using RoomixOS.Application.Spa.Interfaces;
using RoomixOS.Application.Spa.Request;
using RoomixOS.Application.Spa.Response;
using RoomixOS.Domain.Spa.Enums;
using RoomixOS.Infrastructure.Authorization;
using System.Net;

namespace RoomixOS.Api.Controllers.Spa;

/// <summary>
/// Spa operations: treatments, therapists, availability, and appointments
/// </summary>
[ApiController]
[Route("api/hotels/{hotelId:guid}/spa")]
[Authorize(Policy = "SpaServices")]
[ValidateHotelOwnership]
[Produces("application/json")]
public sealed class SpaController : ControllerBase
{
    private readonly ISpaGuestService _guestService;
    private readonly ISpaTherapistService _therapistService;
    private readonly ISpaAppointmentService _appointmentService;

    public SpaController(
        ISpaGuestService guestService,
        ISpaTherapistService therapistService,
        ISpaAppointmentService appointmentService)
    {
        _guestService = guestService ?? throw new ArgumentNullException(nameof(guestService));
        _therapistService = therapistService ?? throw new ArgumentNullException(nameof(therapistService));
        _appointmentService = appointmentService ?? throw new ArgumentNullException(nameof(appointmentService));
    }

    /// <summary>
    /// Get active spa treatments with variants
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>List of treatments</returns>
    /// <response code="200">Treatments retrieved</response>
    /// <response code="400">Invalid request</response>
    /// <response code="404">Hotel not found</response>
    /// <response code="500">Internal server error</response>
    [HttpGet("treatments")]
    [RequirePermission("Spa", "View")]
    [ProducesResponseType(typeof(IReadOnlyList<TreatmentResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<TreatmentResponse>>> GetTreatmentsAsync([FromRoute] Guid hotelId, CancellationToken ct)
    {
        var result = await _guestService.GetTreatmentsAsync(hotelId, ct);
        return result.ToActionResult();
    }


    /// <summary>
    /// Get available 30-minute time slots for a therapist on a date
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="therapistId">Therapist ID</param>
    /// <param name="date">Date</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>List of time slots</returns>
    /// <response code="200">Availability retrieved</response>
    /// <response code="400">Invalid request</response>
    /// <response code="404">Hotel not found</response>
    /// <response code="500">Internal server error</response>
    [HttpGet("availability")]
    [RequirePermission("Spa", "View")]
    [ProducesResponseType(typeof(IReadOnlyList<TimeSlotResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<TimeSlotResponse>>> GetAvailabilityAsync(Guid hotelId, [FromQuery] Guid therapistId, [FromQuery] DateOnly date, CancellationToken ct)
    {
        var result = await _therapistService.GetAvailabilityAsync(hotelId, therapistId, date, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Book a spa appointment (variant optional; default used if available)
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="request">Booking details</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Created appointment</returns>
    /// <response code="201">Appointment booked</response>
    /// <response code="400">Validation or business rule failure</response>
    /// <response code="404">Treatment/Therapist not found</response>
    /// <response code="409">Conflict (overlap)</response>
    [HttpPost("appointments")]
    [RequirePermission("Spa", "Create")]
    [ProducesResponseType(typeof(AppointmentResponse), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Conflict)]
    public async Task<ActionResult<AppointmentResponse>> BookAppointmentAsync(Guid hotelId, [FromBody] BookAppointmentRequest request, CancellationToken ct)
    {
        var result = await _guestService.BookAppointmentAsync(hotelId, request, ct);
        if (result.IsSuccess)
        {
            var location = $"{Request?.Path}/{result.Value!.Id}";
            return Created(location, result.Value);
        }
        return result.ToActionResult();
    }

    /// <summary>
    /// Cancel an appointment (24h window applies)
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="id">Appointment ID</param>
    /// <param name="body">Optional reason</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Status</returns>
    /// <response code="200">Cancelled</response>
    /// <response code="400">Cannot cancel</response>
    /// <response code="404">Hotel or appointment not found</response>
    [HttpPost("appointments/{id:guid}/cancel")]
    [RequirePermission("Spa", "Update")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> CancelAppointmentAsync(Guid hotelId, [FromRoute] Guid id, [FromBody] CancelAppointmentRequest? body, CancellationToken ct)
    {
        var result = await _guestService.CancelAppointmentAsync(hotelId, new CancelAppointmentRequest { AppointmentId = id, Reason = body?.Reason }, ct);
        return result.ToActionResult();
    }


    /// <summary>
    /// Get therapist's own appointments (calendar view)
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="dateFrom">Start date filter (optional)</param>
    /// <param name="dateTo">End date filter (optional)</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>List of appointments</returns>
    /// <response code="200">Appointments retrieved</response>
    /// <response code="403">User is not a therapist</response>
    /// <response code="404">Hotel not found</response>
    [HttpGet("appointments/my")]
    [RequirePermission("Spa", "View")]
    [ProducesResponseType(typeof(IReadOnlyList<AppointmentResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<IReadOnlyList<AppointmentResponse>>> GetMyAppointmentsAsync(Guid hotelId, [FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo, CancellationToken ct)
    {
        var result = await _appointmentService.GetMyAppointmentsAsync(hotelId, dateFrom, dateTo, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get dashboard appointments with filters
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="request">Filter parameters</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>List of appointments</returns>
    /// <response code="200">Appointments retrieved</response>
    /// <response code="404">Hotel not found</response>
    [HttpGet("appointments/dashboard")]
    [RequirePermission("Spa", "View")]
    [ProducesResponseType(typeof(IReadOnlyList<AppointmentResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<IReadOnlyList<AppointmentResponse>>> GetDashboardAppointmentsAsync(Guid hotelId, [FromQuery] GetAppointmentsRequest request, CancellationToken ct)
    {
        var result = await _appointmentService.GetDashboardAppointmentsAsync(hotelId, request, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Get available appointments for assignment (unassigned appointments)
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>List of available appointments</returns>
    /// <response code="200">Available appointments retrieved</response>
    /// <response code="403">User is not a therapist</response>
    /// <response code="404">Hotel not found</response>
    [HttpGet("appointments/available")]
    [RequirePermission("Spa", "View")]
    [ProducesResponseType(typeof(IReadOnlyList<AppointmentResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<IReadOnlyList<AppointmentResponse>>> GetAvailableAppointmentsAsync(Guid hotelId, CancellationToken ct)
    {
        var result = await _appointmentService.GetAvailableAppointmentsAsync(hotelId, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Assign appointments to a therapist
    /// </summary>
    /// <remarks>
    /// Managers can assign to any therapist by providing TherapistId. Therapists can only self-assign (TherapistId must be null).
    /// </remarks>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="request">Appointment IDs to assign, and optional TherapistId for managers</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Success status</returns>
    /// <response code="200">Appointments assigned successfully</response>
    /// <response code="400">TherapistId is required for managers or must be null for therapists</response>
    /// <response code="403">User is not authorized</response>
    /// <response code="404">Hotel, appointments, or therapist not found</response>
    /// <response code="409">Conflict with existing schedule</response>
    [HttpPost("appointments/assign")]
    [RequirePermission("Spa", "Update")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Conflict)]
    public async Task<ActionResult> AssignAppointmentsAsync(Guid hotelId, [FromBody] AssignAppointmentsRequest request, CancellationToken ct)
    {
        var result = await _appointmentService.AssignAppointmentsAsync(hotelId, request, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Update an appointment (guest or staff)
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="id">Appointment ID</param>
    /// <param name="request">Update details</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Updated appointment</returns>
    /// <response code="200">Appointment updated</response>
    /// <response code="400">Invalid request or business rule violation</response>
    /// <response code="404">Hotel or appointment not found</response>
    [HttpPut("appointments/{id:guid}")]
    [RequirePermission("Spa", "Update")]
    [ProducesResponseType(typeof(AppointmentResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult<AppointmentResponse>> UpdateAppointmentAsync(Guid hotelId, [FromRoute] Guid id, [FromBody] UpdateAppointmentRequest request, CancellationToken ct)
    {
        var result = await _appointmentService.UpdateAppointmentAsync(hotelId, id, request, ct);
        return result.ToActionResult();
    }

    /// <summary>
    /// Rate a completed appointment
    /// </summary>
    /// <param name="hotelId">Hotel ID</param>
    /// <param name="id">Appointment ID</param>
    /// <param name="request">Rating and review</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Success status</returns>
    /// <response code="200">Rating saved</response>
    /// <response code="400">Cannot rate (not completed or already rated)</response>
    /// <response code="404">Hotel or appointment not found</response>
    [HttpPost("appointments/{id:guid}/rate")]
    [RequirePermission("Spa", "Update")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> RateAppointmentAsync(Guid hotelId, [FromRoute] Guid id, [FromBody] RateAppointmentRequest request, CancellationToken ct)
    {
        var result = await _appointmentService.RateAppointmentAsync(hotelId, new RateAppointmentRequest { AppointmentId = id, Rating = request.Rating, Review = request.Review }, ct);
        return result.ToActionResult();
    }

}
