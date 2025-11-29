using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Extensions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Request;
using RoomixOS.Application.Auth.Response;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Common;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Auth.Enums;

namespace RoomixOS.Application.Auth.Services;

/// <summary>
/// Core authentication service handling login, registration, and token management
/// </summary>
public sealed class AuthService : IAuthService
{
    private readonly IAuthReadDbContext _authReadContext;
    private readonly IAuthWriteDbContext _authWriteContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IPasswordHashingService _passwordHashingService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IAuthReadDbContext authReadContext,
        IAuthWriteDbContext authWriteContext,
        ICurrentUserContext currentUserContext,
        IPasswordHashingService passwordHashingService,
        IJwtTokenService jwtTokenService,
        ILogger<AuthService> logger)
    {
        _authReadContext = authReadContext ?? throw new ArgumentNullException(nameof(authReadContext));
        _authWriteContext = authWriteContext ?? throw new ArgumentNullException(nameof(authWriteContext));
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));
        _passwordHashingService = passwordHashingService ?? throw new ArgumentNullException(nameof(passwordHashingService));
        _jwtTokenService = jwtTokenService ?? throw new ArgumentNullException(nameof(jwtTokenService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Login attempt for email: {Email}", request.Email);

        // Find user by email
        var user = await _authReadContext.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant() && u.DeletedAt == null, cancellationToken);

        if (user == null || !user.IsActive)
        {
            _logger.LogWarning("Login failed for email: {Email} - User not found or inactive", request.Email);
            return Result<LoginResponse>.Unauthorized("Invalid email or password");
        }

        // Check if account is locked
        if (user.IsLockedOut)
        {
            _logger.LogWarning("Login failed for email: {Email} - Account locked until {LockedUntil}",
                request.Email, user.LockedOutUntil);
            return Result<LoginResponse>.Unauthorized("Account is temporarily locked. Please try again later.");
        }

        // Verify password
        if (!_passwordHashingService.VerifyPassword(request.Password, user.PasswordHash))
        {
            _logger.LogWarning("Login failed for email: {Email} - Invalid password", request.Email);

            // Increment failed login attempts
            await IncrementFailedLoginAttemptsAsync(user, cancellationToken);

            return Result<LoginResponse>.Unauthorized("Invalid email or password");
        }

        // Reset failed login attempts on successful login
        await ResetFailedLoginAttemptsAsync(user, cancellationToken);

        // Update last login timestamp
        user.LastLoginAt = DateTime.UtcNow;

        // Generate tokens
        var roles = user.UserRoles.Select(ur => ur.Role).Where(r => r.IsActive).ToList();
        var (accessToken, expiresAt, jwtId) = await _jwtTokenService.GenerateAccessTokenAsync(user, roles);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        // Save refresh token
        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = refreshToken,
            UserId = user.Id,
            JwtId = jwtId,
            ExpiresAt = DateTime.UtcNow.AddDays(7), // 7 days
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow,
            TenantId = _currentUserContext.TenantId
        };

        _authWriteContext.RefreshTokens.Add(refreshTokenEntity);

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successful login for user: {UserId}", user.Id);

        var loginResponse = new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            TokenType = "Bearer",
            User = user.ToDto(roles)
        };

        return Result<LoginResponse>.Success(loginResponse);
    }

    /// <inheritdoc />
    public async Task<Result<UserResponse>> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Registration attempt for email: {Email}", request.Email);

        // Check if user already exists
        var existingUser = await _authReadContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant(), cancellationToken);

        if (existingUser != null)
        {
            _logger.LogWarning("Registration failed for email: {Email} - User already exists", request.Email);
            return Result<UserResponse>.Conflict("A user with this email address already exists");
        }

        // Create new user
        var user = request.ToEntity(tenantId: _currentUserContext.TenantId);
        user.PasswordHash = _passwordHashingService.HashPassword(request.Password);
        user.CreatedBy = Guid.Empty; // System created
        user.UpdatedBy = Guid.Empty;

        var newUserRole = _authReadContext.Roles.FirstOrDefault(r => r.Name == RoleNames.NewUser);
        if (newUserRole == null)
        {
            _logger.LogWarning("New user role not found");
            return Result<UserResponse>.Conflict("New user role not found");
        }

        var userRole = new UserRole
        {
            UserId = user.Id,
            RoleId = newUserRole.Id,
            TenantId = _currentUserContext.TenantId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty,
        };

        _authWriteContext.UserRoles.Add(userRole);


        _authWriteContext.Users.Add(user);

        // Create default user preferences
        var userPrefExists = await _authReadContext.UserPreferences.AnyAsync(up => up.UserId == user.Id, cancellationToken);
        if (!userPrefExists)
        {
            var userPreference = new UserPreference
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TenantId = _currentUserContext.TenantId,
                Language = UserPreferencesLanguagesConst.Default,
                Theme = UserPreferencesThemesConst.Default,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };
            await _authWriteContext.UserPreferences.AddAsync(userPreference, cancellationToken);
        }

        try
        {
            await _authWriteContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message?.Contains("duplicate key value violates unique constraint") == true)
        {
            _logger.LogWarning("Registration failed for email: {Email} - User already exists (database constraint)", request.Email);
            return Result<UserResponse>.Conflict("A user with this email address already exists");
        }

        _logger.LogInformation("User registered successfully: {UserId}", user.Id);

        var userResponse = user.ToDto([newUserRole]);
        return Result<UserResponse>.Success(userResponse);
    }

    /// <inheritdoc />
    public async Task<Result<RefreshTokenResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Refresh token attempt");

        // Find and validate refresh token
        var refreshToken = await _authReadContext.RefreshTokens
            .IgnoreQueryFilters()
            .Include(rt => rt.User)
                .ThenInclude(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken &&
                                     !rt.IsRevoked &&
                                     rt.ExpiresAt > DateTime.UtcNow,
                               cancellationToken);

        if (refreshToken == null)
        {
            _logger.LogWarning("Refresh token failed - Invalid or expired token");
            return Result<RefreshTokenResponse>.Unauthorized("Invalid or expired refresh token");
        }

        var user = refreshToken.User;
        if (!user.IsActive)
        {
            _logger.LogWarning("Refresh token failed - User inactive: {UserId}", user.Id);
            return Result<RefreshTokenResponse>.Unauthorized("User account is inactive");
        }

        // Generate new tokens
        var roles = user.UserRoles.Select(ur => ur.Role).Where(r => r.IsActive).ToList();
        var (newAccessToken, expiresAt, jwtId) = await _jwtTokenService.GenerateAccessTokenAsync(user, roles);
        var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

        // Revoke old refresh token
        var oldToken = await _authWriteContext.RefreshTokens
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(rt => rt.Id == refreshToken.Id, cancellationToken);
        if (oldToken != null)
        {
            oldToken.IsRevoked = true;
            oldToken.RevokedAt = DateTime.UtcNow;
        }

        // Create new refresh token
        var newRefreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = newRefreshToken,
            UserId = user.Id,
            JwtId = jwtId,
            ExpiresAt = DateTime.UtcNow.AddDays(7), // 7 days
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow,
            TenantId = _currentUserContext.TenantId
        };

        _authWriteContext.RefreshTokens.Add(newRefreshTokenEntity);
        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Refresh token successful for user: {UserId}", user.Id);

        var refreshTokenResponse = new RefreshTokenResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresAt = expiresAt,
            TokenType = "Bearer"
        };

        return Result<RefreshTokenResponse>.Success(refreshTokenResponse);
    }

    /// <inheritdoc />
    public async Task<Result> LogoutAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Logout for user: {UserId}", userId);

        // Revoke all refresh tokens for the user
        var refreshTokens = await _authWriteContext.RefreshTokens
            .Where(rt => rt.UserId == userId && !rt.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var token in refreshTokens)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
        }

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Logout completed for user: {UserId}", userId);

        return Result.Success();
    }

    /// <inheritdoc />
    public async Task<Result> LogoutFromAllDevicesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // Same implementation as LogoutAsync since we're revoking all tokens/sessions anyway
        return await LogoutAsync(userId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Result<bool>> VerifyEmailAsync(string token, CancellationToken cancellationToken = default)
    {
        // TODO: Implement email verification logic
        await Task.Delay(0, cancellationToken);
        throw new NotImplementedException("Email verification not yet implemented");
    }

    /// <inheritdoc />
    public async Task<Result> SendPasswordResetEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        // TODO: Implement password reset email logic
        await Task.Delay(0, cancellationToken);
        throw new NotImplementedException("Password reset email not yet implemented");
    }

    /// <inheritdoc />
    public async Task<Result<bool>> ResetPasswordAsync(string token, string newPassword, CancellationToken cancellationToken = default)
    {
        // TODO: Implement password reset logic
        await Task.Delay(0, cancellationToken);
        throw new NotImplementedException("Password reset not yet implemented");
    }

    /// <inheritdoc />
    public async Task<Result> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Password change request for user: {UserId}", userId);

        var user = await _authWriteContext.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("Password change failed - User not found: {UserId}", userId);
            return Result.NotFound("User not found or inactive");
        }

        // Verify current password
        if (!_passwordHashingService.VerifyPassword(request.CurrentPassword, user.PasswordHash))
        {
            _logger.LogWarning("Password change failed - Invalid current password for user: {UserId}", userId);
            return Result.Unauthorized("Current password is incorrect");
        }

        // Update password
        user.PasswordHash = _passwordHashingService.HashPassword(request.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = userId; // Self-updated

        // Revoke all existing refresh tokens to force re-login
        var refreshTokens = await _authWriteContext.RefreshTokens
            .Where(rt => rt.UserId == userId && !rt.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var token in refreshTokens)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
        }

        await _authWriteContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Password changed successfully for user: {UserId}", userId);

        return Result.Success();
    }

    private async Task IncrementFailedLoginAttemptsAsync(User user, CancellationToken cancellationToken)
    {
        var userEntity = await _authWriteContext.Users
            .FirstOrDefaultAsync(u => u.Id == user.Id, cancellationToken);

        if (userEntity != null)
        {
            userEntity.FailedLoginAttempts++;
            userEntity.UpdatedAt = DateTime.UtcNow;

            // Lock account after 5 failed attempts for 30 minutes
            if (userEntity.FailedLoginAttempts >= 5)
            {
                userEntity.LockedOutUntil = DateTime.UtcNow.AddMinutes(30);
                _logger.LogWarning("Account locked for user: {UserId} due to failed login attempts", user.Id);
            }

            await _authWriteContext.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task ResetFailedLoginAttemptsAsync(User user, CancellationToken cancellationToken)
    {
        var userEntity = await _authWriteContext.Users
            .FirstOrDefaultAsync(u => u.Id == user.Id, cancellationToken);

        if (userEntity != null && userEntity.FailedLoginAttempts > 0)
        {
            userEntity.FailedLoginAttempts = 0;
            userEntity.LockedOutUntil = null;
            userEntity.UpdatedAt = DateTime.UtcNow;

            await _authWriteContext.SaveChangesAsync(cancellationToken);
        }
    }
}
