using RoomixOS.Domain.Common.Enums;

namespace RoomixOS.Application.Auth.Response;

public sealed record UserResponse
{
    public required Guid Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Email { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Department { get; init; }
    public required bool IsActive { get; init; }
    public required bool EmailVerified { get; init; }
    public Gender? Gender { get; init; }
    public Guid? TenantId { get; init; }
    public Guid? HotelId { get; init; }
    public DateTime? LastLoginAt { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required List<RoleResponse> Roles { get; init; } = [];
}
