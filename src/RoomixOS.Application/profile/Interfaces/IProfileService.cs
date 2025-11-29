using RoomixOS.Application.Common;
using RoomixOS.Application.Profile.Response;
using RoomixOS.Application.Profile.Request;

namespace RoomixOS.Application.Profile.Interfaces;

public interface IProfileService {
    /// <summary>
    /// Get the profile of the current user
    /// </summary>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The profile</returns>
    Task<Result<ProfileDetailsResponse>> GetProfileAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Update the profile of the current user
    /// </summary>
    /// <param name="request">The profile request</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The profile</returns>
    Task<Result<ProfileDetailsResponse>> UpdateProfileAsync(ProfileDetailsRequest request, CancellationToken cancellationToken = default);
}