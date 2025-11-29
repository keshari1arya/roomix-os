using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RoomixOS.Application.Profile.Response;
using RoomixOS.Application.Profile.Interfaces;
using RoomixOS.Application.Abstractions;
using RoomixOS.Api.Extensions;
using RoomixOS.Application.Profile.Request;

namespace RoomixOS.Api.Controllers.Profile;

[ApiController]
[Route("api/profile")]
[Produces("application/json")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;
    // private readonly ICurrentUserContext _currentUserContext;

    public ProfileController(IProfileService profileService, ICurrentUserContext currentUserContext){
        _profileService = profileService;
        // _currentUserContext = currentUserContext;
    }

    /// <summary>
    /// Get the current user's profile information
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>User profile details</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ProfileDetailsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProfileDetailsResponse>> GetProfile(CancellationToken cancellationToken = default)
    {
        var profile = await _profileService.GetProfileAsync(cancellationToken);
        return profile.ToActionResult();
    }

    /// <summary>
    /// Update the current user's profile information
    /// </summary>
    /// <param name="request">Profile update details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated profile details</returns>
    [HttpPut]
    [ProducesResponseType(typeof(ProfileDetailsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProfileDetailsResponse>> UpdateProfile([FromBody] ProfileDetailsRequest request, CancellationToken cancellationToken = default)
    {
        var profile = await _profileService.UpdateProfileAsync(request, cancellationToken);
        return profile.ToActionResult();
    }
}