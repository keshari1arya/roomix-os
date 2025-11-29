using System.Security.Claims;
using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Application.Auth.Interfaces;

public interface IJwtTokenService
{
    /// <summary>
    /// Generates a JWT access token for the user
    /// </summary>
    /// <param name="user">The user entity</param>
    /// <param name="roles">The user's roles</param>
    /// <returns>Token information including the token string, expiration, and JWT ID</returns>
    Task<(string Token, DateTime ExpiresAt, string JwtId)> GenerateAccessTokenAsync(User user, IEnumerable<Role> roles);

    /// <summary>
    /// Generates a refresh token
    /// </summary>
    /// <returns>The refresh token string</returns>
    string GenerateRefreshToken();

    /// <summary>
    /// Validates a JWT token and returns the claims
    /// </summary>
    /// <param name="token">The JWT token to validate</param>
    /// <returns>The claims principal if valid, null otherwise</returns>
    ClaimsPrincipal? ValidateToken(string token);

    /// <summary>
    /// Extracts the user ID from a JWT token
    /// </summary>
    /// <param name="token">The JWT token</param>
    /// <returns>The user ID if found, null otherwise</returns>
    Guid? GetUserIdFromToken(string token);

    /// <summary>
    /// Extracts the tenant ID from a JWT token
    /// </summary>
    /// <param name="token">The JWT token</param>
    /// <returns>The tenant ID if found, null otherwise</returns>
    Guid? GetTenantIdFromToken(string token);

    /// <summary>
    /// Gets the remaining time until token expiration
    /// </summary>
    /// <param name="token">The JWT token</param>
    /// <returns>The remaining time, null if token is invalid or expired</returns>
    TimeSpan? GetTokenRemainingTime(string token);
}
