using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Common;

namespace RoomixOS.Application.Auth.Interfaces;

public interface IAuthService
{
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<Result<UserResponse>> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken = default);
    Task<Result<RefreshTokenResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);
    Task<Result> LogoutAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Result> LogoutFromAllDevicesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Result<bool>> VerifyEmailAsync(string token, CancellationToken cancellationToken = default);
    Task<Result> SendPasswordResetEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Result<bool>> ResetPasswordAsync(string token, string newPassword, CancellationToken cancellationToken = default);
    Task<Result> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);
}
