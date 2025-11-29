using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Abstractions;
using RoomixOS.Domain.Auth.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace RoomixOS.Infrastructure.Services;

/// <summary>
/// JWT token service implementation for generating and validating JWT access tokens and refresh tokens
/// </summary>
public sealed class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly string _secretKey;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _expiryInMinutes;

    public JwtTokenService(IConfiguration configuration, ICurrentUserContext currentUserContext)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));

        var jwtSection = _configuration.GetSection("JWT");
        _secretKey = jwtSection["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");
        _issuer = jwtSection["Issuer"] ?? throw new InvalidOperationException("JWT Issuer not configured");
        _audience = jwtSection["Audience"] ?? throw new InvalidOperationException("JWT Audience not configured");
        _expiryInMinutes = int.Parse(jwtSection["ExpiryInMinutes"] ?? "60");
    }

    /// <inheritdoc />
    public async Task<(string Token, DateTime ExpiresAt, string JwtId)> GenerateAccessTokenAsync(User user, IEnumerable<Role> roles)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_expiryInMinutes);
        var jwtId = Guid.NewGuid().ToString();

        var tenantId = user.TenantId?.ToString() ?? _currentUserContext.TenantId.ToString();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
            new(ClaimTypes.GivenName, user.FirstName),
            new(ClaimTypes.Surname, user.LastName),
            new("tenant_id", tenantId),
            new("hotel_id", user.HotelId?.ToString() ?? string.Empty),
            new("user_type", "Staff"), // Could be enhanced based on user type
            new(ClaimTypes.AuthenticationInstant, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
            new(JwtRegisteredClaimNames.Jti, jwtId)
        };

        // Add role claims only - permissions are resolved via cache service
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role.Name));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            Issuer = _issuer,
            Audience = _audience,
            SigningCredentials = credentials
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        var accessToken = tokenHandler.WriteToken(token);

        return await Task.FromResult((Token: accessToken, ExpiresAt: expiresAt, JwtId: jwtId));
    }

    /// <inheritdoc />
    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);

        var token = Convert.ToBase64String(randomBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');

        return $"{Guid.NewGuid()}.{token}.{Guid.NewGuid()}";
    }

    /// <inheritdoc />
    public ClaimsPrincipal? ValidateToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_secretKey);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _issuer,
                ValidateAudience = true,
                ValidAudience = _audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
            return principal;
        }
        catch
        {
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<bool> IsTokenValidAsync(string token)
    {
        var principal = ValidateToken(token);
        return await Task.FromResult(principal != null);
    }

    /// <inheritdoc />
    public Guid? GetUserIdFromToken(string token)
    {
        var principal = ValidateToken(token);
        var userIdStr = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdStr, out var userId) ? userId : null;
    }

    /// <inheritdoc />
    public Guid? GetTenantIdFromToken(string token)
    {
        var principal = ValidateToken(token);
        var tenantIdStr = principal?.FindFirst("tenant_id")?.Value;
        return Guid.TryParse(tenantIdStr, out var tenantId) ? tenantId : null;
    }

    /// <inheritdoc />
    public TimeSpan? GetTokenRemainingTime(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwt = tokenHandler.ReadJwtToken(token);

            if (jwt.ValidTo == DateTime.MinValue)
                return null;

            var remaining = jwt.ValidTo - DateTime.UtcNow;
            return remaining > TimeSpan.Zero ? remaining : null;
        }
        catch
        {
            return null;
        }
    }
}
