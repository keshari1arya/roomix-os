using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Auth.UserPreferences;
using RoomixOS.Application.Auth.UserPreferences.Request;
using RoomixOS.Application.Auth.UserPreferences.Response;

namespace RoomixOS.Api.Controllers.Auth;

/// <summary>
/// Controller for managing user preferences
/// Following RoomixOS standards with proper authorization and strong typing
/// </summary>
[ApiController]
[Route("api/user/preferences")]
[Authorize] // All endpoints require authentication
[Produces("application/json")]
public class UserPreferencesController : ControllerBase
{
    private readonly IUserPreferencesService _userPreferencesService;

    public UserPreferencesController(IUserPreferencesService userPreferencesService)
    {
        _userPreferencesService = userPreferencesService;
    }

    /// <summary>
    /// Gets the current user's preferences
    /// Creates default preferences if none exist
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>User preferences</returns>
    [HttpGet]
    [ProducesResponseType(typeof(UserPreferencesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserPreferencesResponse>> GetUserPreferences(
        CancellationToken cancellationToken)
    {
        var preferences = await _userPreferencesService.GetUserPreferencesAsync(cancellationToken);
        return preferences.ToActionResult();
    }

    /// <summary>
    /// Updates the current user's preferences
    /// Validates all input according to supported languages and themes
    /// Validates hotel existence if DefaultHotelId is provided
    /// </summary>
    /// <param name="request">Update preferences request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated user preferences</returns>
    [HttpPut]
    [ProducesResponseType(typeof(UserPreferencesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserPreferencesResponse>> UpdateUserPreferences(
        [FromBody] UpdateUserPreferencesRequest request,
        CancellationToken cancellationToken)
    {
        var preferences = await _userPreferencesService.UpdateUserPreferencesAsync(request, cancellationToken);
        return preferences.ToActionResult();
    }

    /// <summary>
    /// Set DefaultHotelId.
    /// </summary>
    /// <param name="request">Update preferences request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated user preferences</returns>
    [HttpPut("default-hotel")]
    [ProducesResponseType(typeof(UserPreferencesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserPreferencesResponse>> SetDefaultHotelId(
        [FromBody] SetDefaultHotelIdRequest request,
        CancellationToken cancellationToken)
    {
        var preferences = await _userPreferencesService.SetDefaultHotelIdAsync(request, cancellationToken);
        return preferences.ToActionResult();
    }
}