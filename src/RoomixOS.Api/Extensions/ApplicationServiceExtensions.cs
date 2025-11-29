using Microsoft.Extensions.DependencyInjection;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Application.Auth.Services;
using RoomixOS.Application.Auth.UserPreferences;
using RoomixOS.Application.GuestExperience.Interfaces;
using RoomixOS.Application.GuestExperience.Services;
using RoomixOS.Application.Hotels.Interfaces;
using RoomixOS.Application.Hotels.Services;
using RoomixOS.Application.Housekeeping.Interfaces;
using RoomixOS.Application.Housekeeping.Services;
using RoomixOS.Application.Maintenance.Interfaces;
using RoomixOS.Application.Maintenance.Services;
using RoomixOS.Application.Transport.Interfaces;
using RoomixOS.Application.Transport.Services;
using RoomixOS.Application.Laundry.Interfaces;
using RoomixOS.Application.Laundry.Services;
using RoomixOS.Application.Profile.Interfaces;
using RoomixOS.Application.Profile.Services;
using RoomixOS.Application.Restaurant.Interfaces;
using RoomixOS.Application.Restaurant.Services;
using RoomixOS.Application.Spa.Interfaces;
using RoomixOS.Application.Spa.Services;
using RoomixOS.Application.Tenant.Interfaces;
using RoomixOS.Application.Tenant.Services;
using RoomixOS.Application.Tenant.Subscription.Interfaces;
using RoomixOS.Application.Tenant.Subscription.Services;
using RoomixOS.Application.Common.Interfaces;
using RoomixOS.Application.Common.Services;

namespace RoomixOS.Api.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Auth & Users
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleManagementService, RoleManagementService>();
        services.AddScoped<IRoleHierarchyService, RoleHierarchyService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IPermissionManagementService, PermissionManagementService>();
        services.AddScoped<IUserPreferencesService, UserPreferencesService>();

        // Profile
        services.AddScoped<IProfileService, ProfileService>();

        // Hotels
        services.AddScoped<IHotelService, HotelService>();
        services.AddScoped<IQRCodeService, QRCodeService>();
        services.AddScoped<IRoomAvailabilityService, RoomAvailabilityService>();
        services.AddScoped<IGuestCheckInService, GuestCheckInService>();

        // Tenant
        services.AddScoped<ITenantService, TenantService>();
        services.AddScoped<IRoomService, RoomService>();

        // Guest Experience
        services.AddScoped<IGuestExperienceService, GuestExperienceService>();
        services.AddScoped<IPinResetLogService, PinResetLogService>();
        services.AddScoped<IGuestCartService, GuestCartService>();
        services.AddScoped<IGuestOrderService, GuestOrderService>();

        // Subscription
        services.AddScoped<ISubscriptionService, SubscriptionService>();

        // Restaurant
        services.AddScoped<IRestaurantManagementService, RestaurantManagementService>();
        services.AddScoped<IMenuService, MenuService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IKitchenService, KitchenService>();
        services.AddScoped<IRestaurantService, RestaurantService>();
        services.AddScoped<IMenuBulkUploadService, MenuBulkUploadService>();
        services.AddScoped<IMenuExcelParserService, MenuExcelParserService>();
        services.AddScoped<IMenuBulkUploadValidatorService, MenuBulkUploadValidatorService>();
        services.AddScoped<IMenuExcelTemplateService, MenuExcelTemplateService>();
        services.AddScoped<IRestaurantEventLoggingService, RestaurantEventLoggingService>();

        // Housekeeping services
        services.AddScoped<IHousekeepingService, HousekeepingService>();
        services.AddScoped<IStatusTransitionService, StatusTransitionService>();
        services.AddScoped<IHousekeepingAnalyticsService, HousekeepingAnalyticsService>();

        // Maintenance services
        services.AddScoped<IMaintenanceService, MaintenanceService>();

        // Transport services
        services.AddScoped<ITransportService, TransportService>();

        // Laundry services
        services.AddScoped<ILaundryService, LaundryService>();

        // Spa Services (refactored into separate services)
        services.AddScoped<ISpaGuestService, RoomixOS.Application.Spa.Services.Guest.SpaGuestService>();
        services.AddScoped<ISpaTreatmentService, RoomixOS.Application.Spa.Services.Admin.SpaTreatmentService>();
        services.AddScoped<ISpaTherapistService, RoomixOS.Application.Spa.Services.Admin.SpaTherapistService>();
        services.AddScoped<ISpaAppointmentService, RoomixOS.Application.Spa.Services.Appointment.SpaAppointmentService>();
        services.AddScoped<ISpaCapacityService, RoomixOS.Application.Spa.Services.Admin.SpaCapacityService>();

        // Common Services
        services.AddScoped<IHotelValidationService, HotelValidationService>();

        return services;
    }
}


