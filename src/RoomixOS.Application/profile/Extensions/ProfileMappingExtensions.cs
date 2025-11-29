using RoomixOS.Application.Auth.Extensions;
using RoomixOS.Application.Profile.Response;
using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Application.Profile.Extensions;

public static class ProfileMappingExtensions{
    public static ProfileDetailsResponse ToDto(this User user){
        return new ProfileDetailsResponse{
            Id = user.Id,
            Name = user.FirstName + " " + user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Department = user.Department,
            Roles = user.UserRoles?
                .Where(ur => ur.Role != null)
                .Select(ur => ur.Role!.ToDto())
                .ToList() ?? [],
            IsActive = user.IsActive,
            EmailVerified = user.IsEmailVerified,
            TenantId = user.TenantId ?? Guid.Empty,
            HotelId = user.HotelId,
        };
    }

}