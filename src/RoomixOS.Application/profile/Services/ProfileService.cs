
using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Application.Profile.Extensions;
using RoomixOS.Application.Profile.Interfaces;
using RoomixOS.Application.Profile.Response;
using RoomixOS.Application.Profile.Request;

namespace RoomixOS.Application.Profile.Services;

public sealed class ProfileService : IProfileService {
    private readonly IAuthReadDbContext _authReadContext;
    private readonly IAuthWriteDbContext _authWriteContext;
    private readonly ICurrentUserContext _currentUserContext;

    public ProfileService(
        IAuthReadDbContext authReadContext, 
        IAuthWriteDbContext authWriteContext,
        ICurrentUserContext currentUserContext)
    {
        _authReadContext = authReadContext;
        _authWriteContext = authWriteContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<ProfileDetailsResponse>> GetProfileAsync(CancellationToken cancellationToken = default){
         var profile = await _authReadContext.Users
             .Include(u => u.UserRoles)
                 .ThenInclude(ur => ur.Role)
                     .ThenInclude(r => r.Department)
             .FirstOrDefaultAsync(u => u.Id == _currentUserContext.UserId, cancellationToken);
         if (profile == null){
            return Result<ProfileDetailsResponse>.NotFound("Profile not found");
         }
         var response = profile.ToDto();
         return Result<ProfileDetailsResponse>.Success(response);
    }

    public async Task<Result<ProfileDetailsResponse>> UpdateProfileAsync(ProfileDetailsRequest request, CancellationToken cancellationToken = default){
        // Find the user to update
        var user = await _authWriteContext.Users.FirstOrDefaultAsync(u => u.Id == _currentUserContext.UserId, cancellationToken);
        if (user == null){
            return Result<ProfileDetailsResponse>.NotFound("Profile not found");
        }

        var nameParts = request.Name.Split(' ', 2);
        user.FirstName = nameParts[0];
        user.LastName = nameParts.Length > 1 ? nameParts[1] : string.Empty;
        user.Email = request.Email;
        user.PhoneNumber = request.PhoneNumber;

        // Save changes
        await _authWriteContext.SaveChangesAsync(cancellationToken);

        // Return updated profile data
        var updatedProfile = await _authReadContext.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.Department)
            .FirstOrDefaultAsync(u => u.Id == _currentUserContext.UserId, cancellationToken);

        if (updatedProfile == null){
            return Result<ProfileDetailsResponse>.NotFound("Profile not found after update");
        }

        var response = updatedProfile.ToDto();
        return Result<ProfileDetailsResponse>.Success(response);
    }
}