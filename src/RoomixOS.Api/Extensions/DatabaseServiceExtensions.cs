using Microsoft.EntityFrameworkCore;
using RoomixOS.Infrastructure.Data.Contexts;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Tenant.Abstractions;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Application.Restaurant.Abstractions;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.Notifications.Abstractions;
using RoomixOS.Application.Assets.Abstractions;
using RoomixOS.Application.Spa.Abstractions;
using RoomixOS.Application.Housekeeping.Abstractions;
using RoomixOS.Application.Maintenance.Abstractions;
using RoomixOS.Application.Transport.Abstractions;
using RoomixOS.Application.Laundry.Abstractions;

namespace RoomixOS.Api.Extensions;

/// <summary>
/// Database service registration extensions
/// Registers all module-specific database contexts
/// </summary>
public static class DatabaseServiceExtensions
{
    /// <summary>
    /// Registers all database-related services
    /// </summary>
    public static IServiceCollection AddDatabaseServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Register the main DbContext
        services.AddDbContext<RoomixDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        // Register module-specific contexts (all point to the same RoomixDbContext instance)
        services.AddScoped<IAuthReadDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());
        services.AddScoped<IAuthWriteDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());

        services.AddScoped<ITenantReadDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());
        services.AddScoped<ITenantWriteDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());

        services.AddScoped<IHotelsReadDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());
        services.AddScoped<IHotelsWriteDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());

        services.AddScoped<IRestaurantReadDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());
        services.AddScoped<IRestaurantWriteDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());

        services.AddScoped<IGuestExperienceReadDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());
        services.AddScoped<IGuestExperienceWriteDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());

        services.AddScoped<INotificationReadDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());
        services.AddScoped<INotificationWriteDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());

        services.AddScoped<IAssetReadDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());
        services.AddScoped<IAssetWriteDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());

        services.AddScoped<ISpaReadDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());
        services.AddScoped<ISpaWriteDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());

        services.AddScoped<IHousekeepingReadDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());
        services.AddScoped<IHousekeepingWriteDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());

        services.AddScoped<IMaintenanceReadDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());
        services.AddScoped<IMaintenanceWriteDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());

        services.AddScoped<ITransportReadDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());
        services.AddScoped<ITransportWriteDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());

        services.AddScoped<ILaundryReadDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());
        services.AddScoped<ILaundryWriteDbContext>(provider => provider.GetRequiredService<RoomixDbContext>());

        return services;
    }
}

