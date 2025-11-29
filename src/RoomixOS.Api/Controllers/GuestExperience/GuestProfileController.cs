using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Response;
using RoomixOS.Infrastructure.Authorization;

namespace RoomixOS.Api.Controllers.GuestExperience;

/// <summary>
/// Provides guest profile utilities for the current authenticated guest session.
/// </summary>
[ApiController]
[Route("api/guest/profile")]
[Authorize(Policy = "GuestServices")]
[Produces("application/json")]
public sealed class GuestProfileController : ControllerBase
{
    private readonly IGuestExperienceService _guestService;

    public GuestProfileController(IGuestExperienceService guestService)
    {
        _guestService = guestService;
    }

    /// <summary>
    /// Returns the current guest's check-in and check-out window for a specific hotel and room.
    /// </summary>
    /// <param name="hotelId">Hotel identifier</param>
    /// <param name="roomId">Room identifier</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Guest stay window containing check-in and check-out dates</returns>
    /// <response code="200">Stay window returned successfully</response>
    /// <response code="400">Missing or invalid parameters</response>
    /// <response code="404">Guest not found or not checked in</response>
    [HttpGet("stay-window")]
    [RequirePermission("GuestExperience", "View")]
    [ProducesResponseType(typeof(GuestStayWindowResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GuestStayWindowResponse>> GetStayWindow([FromQuery] Guid hotelId, [FromQuery] Guid roomId, CancellationToken ct)
    {
        var result = await _guestService.GetCurrentGuestStayWindowAsync(hotelId, roomId, ct);
        return result.ToActionResult();
    }
}


