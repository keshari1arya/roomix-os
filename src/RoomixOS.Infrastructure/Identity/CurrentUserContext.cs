using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
using System.Security.Claims;

namespace RoomixOS.Infrastructure.Identity;

/// <summary>
/// Implementation of current user context that extracts user information from JWT claims
/// </summary>
public sealed class CurrentUserContext : ICurrentUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IServiceProvider _serviceProvider;

    public CurrentUserContext(IHttpContextAccessor httpContextAccessor, IServiceProvider serviceProvider)
    {
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    /// <inheritdoc />
    public Guid UserId
    {
        get
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(userIdClaim, out var userId) ? userId : Guid.Empty;
        }
    }

    /// <inheritdoc />
    public string Email
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
        }
    }

    /// <inheritdoc />
    public string FirstName
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.GivenName)?.Value ?? string.Empty;
        }
    }

    /// <inheritdoc />
    public string LastName
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Surname)?.Value ?? string.Empty;
        }
    }

    /// <inheritdoc />
    public string FullName
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
        }
    }

    /// <inheritdoc />
    public Guid TenantId
    {
        get
        {
            var tenantIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("tenant_id")?.Value;
            return Guid.TryParse(tenantIdClaim, out var tenantId) ? tenantId : Guid.Empty;
        }
    }

    /// <inheritdoc />
    public Guid? HotelId
    {
        get
        {
            var hotelIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("hotel_id")?.Value;
            if (string.IsNullOrEmpty(hotelIdClaim))
                return null;
            return Guid.TryParse(hotelIdClaim, out var hotelId) ? hotelId : null;
        }
    }

    /// <inheritdoc />
    public IEnumerable<string> Roles
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.FindAll(ClaimTypes.Role)?.Select(c => c.Value) ?? Enumerable.Empty<string>();
        }
    }


    /// <inheritdoc />
    public async Task<IEnumerable<string>> GetPermissionsAsync(CancellationToken cancellationToken = default)
    {
        var roles = Roles.ToList();
        if (roles.Count == 0)
        {
            return [];
        }

        // Get the role permission cache service
        var cacheService = _serviceProvider.GetService<IRolePermissionCacheService>();
        if (cacheService != null)
        {
            return await cacheService.GetRolePermissionsAsync(roles, cancellationToken);
        }

        // No fallback - return empty if cache service unavailable
        return [];
    }

    /// <inheritdoc />
    public bool IsAuthenticated
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        }
    }

    /// <inheritdoc />
    public bool HasRole(string role)
    {
        return _httpContextAccessor.HttpContext?.User?.IsInRole(role) ?? false;
    }

    /// <inheritdoc />
    public bool HasAnyRole(params string[] roles)
    {
        return roles.Any(role => HasRole(role));
    }
}
