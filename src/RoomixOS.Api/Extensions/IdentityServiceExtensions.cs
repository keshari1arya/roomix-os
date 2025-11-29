using RoomixOS.Application.Abstractions;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Infrastructure.Identity;
using RoomixOS.Infrastructure.Services;

namespace RoomixOS.Api.Extensions;

/// <summary>
/// Identity service registration extensions
/// Registers authentication, authorization, and user context services
/// </summary>
public static class IdentityServiceExtensions
{
    /// <summary>
    /// Registers all identity-related services including CurrentUserContext, JWT, and caching
    /// </summary>
    public static IServiceCollection AddIdentityServices(this IServiceCollection services)
    {
        // Register JWT Token Service
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        
        // Register Password Hashing Service
        services.AddScoped<IPasswordHashingService, PasswordHashingService>();
        
        // Register Role Permission Cache Service
        services.AddScoped<IRolePermissionCacheService, RolePermissionCacheService>();
        
        // Register Current User Context with service locator pattern
        services.AddScoped<ICurrentUserContext>(serviceProvider =>
        {
            var httpContextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
            return new CurrentUserContext(httpContextAccessor, serviceProvider);
        });
        
        // Add Memory Cache for role permissions
        services.AddMemoryCache();
        
        // Add HTTP Context Accessor
        services.AddHttpContextAccessor();
        
        return services;
    }
}