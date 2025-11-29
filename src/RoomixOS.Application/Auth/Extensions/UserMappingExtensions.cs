using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Application.Auth.Extensions;

public static class UserMappingExtensions
{
    public static UserResponse ToDto(this User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Department = user.Department,
            IsActive = user.IsActive,
            EmailVerified = user.IsEmailVerified,
            Gender = user.Gender,
            TenantId = user.TenantId,
            HotelId = user.HotelId,
            LastLoginAt = user.LastLoginAt,
            CreatedAt = user.CreatedAt,
            Roles = user.UserRoles?.Where(ur => ur.Role != null).Select(ur => ur.Role!.ToDto()).ToList() ?? []
        };
    }

    public static UserResponse ToDto(this User user, IEnumerable<Role> roles)
    {
        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Department = user.Department,
            IsActive = user.IsActive,
            EmailVerified = user.IsEmailVerified,
            Gender = user.Gender,
            TenantId = user.TenantId,
            HotelId = user.HotelId,
            LastLoginAt = user.LastLoginAt,
            CreatedAt = user.CreatedAt,
            Roles = roles.Select(r => r.ToDto()).ToList()
        };
    }

    public static User ToEntity(this RegisterUserRequest dto, Guid? tenantId = null, Guid? hotelId = null)
    {
        return new User
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email.ToLowerInvariant(),
            PhoneNumber = dto.PhoneNumber,
            Department = dto.Department,
            TenantId = tenantId,
            HotelId = hotelId ?? dto.HotelId,
            IsActive = true,
            IsEmailVerified = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public static User ToEntity(this CreateUserRequest dto, string passwordHash, Guid tenantId, Guid currentUserId)
    {
        return new User
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email.ToLowerInvariant(),
            PhoneNumber = dto.PhoneNumber,
            Department = dto.Department,
            TenantId = tenantId,
            HotelId = dto.HotelId,
            Gender = dto.Gender,
            PasswordHash = passwordHash,
            IsActive = true,
            IsEmailVerified = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedBy = currentUserId,
            UpdatedBy = currentUserId
        };
    }

    public static void UpdateFromDto(this User user, UpdateUserRequest dto)
    {
        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.PhoneNumber = dto.PhoneNumber;
        user.Department = dto.Department;
        user.HotelId = dto.HotelId;
        user.Gender = dto.Gender;
        user.IsActive = dto.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
    }

    public static IEnumerable<UserResponse> ToDto(this IEnumerable<User> users)
    {
        return users.Select(user => user.ToDto());
    }
}
