using RoomixOS.Application.Auth.Response;

namespace RoomixOS.Application.Profile.Response;

public sealed record ProfileDetailsResponse
{
    public required Guid Id { get; init; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; } = string.Empty;
    public string? Department { get; init; } = string.Empty;
    public required List<RoleResponse> Roles { get; init; } = [];
    public required bool IsActive { get; init; }
    public required bool EmailVerified { get; init; }
    public required Guid TenantId { get; init; }
    public required Guid? HotelId { get; init; }
}
