using Microsoft.EntityFrameworkCore;
using RoomixOS.Application.Abstractions;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Tenant.Entities;
using RoomixOS.Domain.Hotels.Entities;
using RoomixOS.Domain.Tenant.Subscription.Entities;
using RoomixOS.Domain.GuestExperience.Entities;
using RoomixOS.Domain.Notifications.Entities;
using RoomixOS.Domain.Restaurant.Entities;
using RoomixOS.Domain.Assets.Entities;
using RoomixOS.Domain.Spa.Entities;
using RoomixOS.Domain.Housekeeping.Entities;
using RoomixOS.Domain.Transport.Entities;
using RoomixOS.Domain.Maintenance.Entities;
using RoomixOS.Domain.Laundry.Entities;
using RoomixOS.Application.Auth.Abstractions;
using RoomixOS.Application.Tenant.Abstractions;
using RoomixOS.Application.Hotels.Abstractions;
using RoomixOS.Application.Restaurant.Abstractions;
using RoomixOS.Application.GuestExperience.Abstractions;
using RoomixOS.Application.Notifications.Abstractions;
using RoomixOS.Application.Assets.Abstractions;
using RoomixOS.Application.Common.Abstractions;
using RoomixOS.Application.Spa.Abstractions;
using RoomixOS.Application.Housekeeping.Abstractions;
using RoomixOS.Application.Transport.Abstractions;
using RoomixOS.Application.Maintenance.Abstractions;
using RoomixOS.Application.Laundry.Abstractions;
using RoomixOS.Infrastructure.Data.Extensions;
using AuthUser = RoomixOS.Domain.Auth.Entities.User;
using AuthRole = RoomixOS.Domain.Auth.Entities.Role;
using AuthUserRole = RoomixOS.Domain.Auth.Entities.UserRole;

namespace RoomixOS.Infrastructure.Data.Contexts;

/// <summary>
/// Unified database context for RoomixOS
/// Implements all module-specific interfaces for proper module isolation
/// </summary>
public class RoomixDbContext : DbContext,
    // Auth module interfaces
    IAuthReadDbContext, IAuthWriteDbContext,
    // Tenant module interfaces
    ITenantReadDbContext, ITenantWriteDbContext,
    // Hotels module interfaces
    IHotelsReadDbContext, IHotelsWriteDbContext,
    // Restaurant module interfaces
    IRestaurantReadDbContext, IRestaurantWriteDbContext,
    // GuestExperience module interfaces
    IGuestExperienceReadDbContext, IGuestExperienceWriteDbContext,
    // Notification module interfaces
    INotificationReadDbContext, INotificationWriteDbContext,
    // Asset module interfaces
    IAssetReadDbContext, IAssetWriteDbContext,
    // Spa module interfaces
    ISpaReadDbContext, ISpaWriteDbContext,
    // Housekeeping module interfaces
    IHousekeepingReadDbContext, IHousekeepingWriteDbContext,
    // Transport module interfaces
    ITransportReadDbContext, ITransportWriteDbContext,
    // Maintenance module interfaces
    IMaintenanceReadDbContext, IMaintenanceWriteDbContext,
    // Laundry module interfaces
    ILaundryReadDbContext, ILaundryWriteDbContext
{
    private readonly ICurrentUserContext _currentUserContext;
    public Guid CurrentTenantId => _currentUserContext.TenantId;

    public RoomixDbContext(DbContextOptions<RoomixDbContext> options, ICurrentUserContext currentUserContext)
        : base(options)
    {
        _currentUserContext = currentUserContext;
    }

    // Auth entities
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    public DbSet<AuthUser> Users { get; set; } = null!;
    public DbSet<AuthRole> Roles { get; set; } = null!;
    public DbSet<AuthUserRole> UserRoles { get; set; } = null!;
    public DbSet<Permission> Permissions { get; set; } = null!;
    public DbSet<RolePermission> RolePermissions { get; set; } = null!;
    public DbSet<UserPreference> UserPreferences { get; set; } = null!;
    public DbSet<Department> Departments { get; set; } = null!;

    // Tenant entities
    public DbSet<Tenant> Tenants { get; set; } = null!;

    // Hotel entities
    public DbSet<Hotel> Hotels { get; set; } = null!;
    public DbSet<Room> Rooms { get; set; } = null!;

    // Subscription entities
    public DbSet<SubscriptionPackage> SubscriptionPackages { get; set; } = null!;
    public DbSet<TenantSubscription> TenantSubscriptions { get; set; } = null!;
    public DbSet<PackageFeature> PackageFeatures { get; set; } = null!;

    // Guest Services entities
    public DbSet<Guest> Guests { get; set; } = null!;
    public DbSet<GuestLoginSession> GuestLoginSessions { get; set; } = null!;
    public DbSet<QRAccess> QRAccess { get; set; } = null!;
    public DbSet<QRScanLog> QRScanLogs { get; set; } = null!;
    public DbSet<PinResetLog> PinResetLogs { get; set; } = null!;
    public DbSet<ServiceRequest> ServiceRequests { get; set; } = null!;
    public DbSet<ServiceRequestUpdate> ServiceRequestUpdates { get; set; } = null!;
    public DbSet<GuestCart> GuestCarts { get; set; } = null!;
    public DbSet<GuestCartItem> GuestCartItems { get; set; } = null!;

    // Notification entities
    public DbSet<Notification> Notifications { get; set; } = null!;
    public DbSet<NotificationTemplate> NotificationTemplates { get; set; } = null!;

    // Restaurant entities
    public DbSet<RoomixOS.Domain.Restaurant.Entities.Restaurant> Restaurants { get; set; } = null!;
    public DbSet<Menu> Menus { get; set; } = null!;
    public DbSet<MenuCategory> MenuCategories { get; set; } = null!;
    public DbSet<MenuItem> MenuItems { get; set; } = null!;
    public DbSet<RestaurantOrder> RestaurantOrders { get; set; } = null!;
    public DbSet<RestaurantOrderItem> RestaurantOrderItems { get; set; } = null!;
    public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; } = null!;

    // Restaurant analytics and logging entities
    public DbSet<RestaurantEvent> RestaurantEvents { get; set; } = null!;
    public DbSet<RestaurantOrderFeedback> RestaurantOrderFeedbacks { get; set; } = null!;
    public DbSet<MenuChangeLog> MenuChangeLogs { get; set; } = null!;
    public DbSet<InventoryEventLog> InventoryEventLogs { get; set; } = null!;
    public DbSet<RestaurantDataRetentionPolicy> RestaurantDataRetentionPolicies { get; set; } = null!;

    // Asset entities
    public DbSet<Asset> Assets { get; set; } = null!;

    // Spa entities
    public DbSet<SpaTreatment> SpaTreatments { get; set; } = null!;
    public DbSet<Therapist> Therapists { get; set; } = null!;
    public DbSet<SpaAppointment> SpaAppointments { get; set; } = null!;
    public DbSet<TherapistSchedule> TherapistSchedules { get; set; } = null!;
    public DbSet<SpaTreatmentVariant> SpaTreatmentVariants { get; set; } = null!;
    public DbSet<SpaDayCapacity> SpaDayCapacities { get; set; } = null!;
    public DbSet<SpaAppointmentAssignment> SpaAppointmentAssignments { get; set; } = null!;
    public DbSet<SpaSettings> SpaSettings { get; set; } = null!;

    // Housekeeping entities
    public DbSet<HousekeepingRequest> HousekeepingRequests { get; set; } = null!;
    public DbSet<CleaningTask> CleaningTasks { get; set; } = null!;
    public DbSet<AmenityRequest> AmenityRequests { get; set; } = null!;
    public DbSet<HousekeepingRequestStatusLog> HousekeepingRequestStatusLogs { get; set; } = null!;

    // Transport entities
    public DbSet<TransportRequest> TransportRequests { get; set; } = null!;

    // Maintenance entities
    public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; } = null!;

    // Laundry entities
    public DbSet<LaundryRequest> LaundryRequests { get; set; } = null!;
    public DbSet<LaundryItem> LaundryItems { get; set; } = null!;
    public DbSet<LaundryProcessingLog> LaundryProcessingLogs { get; set; } = null!;

    // Module-specific interface implementations

    // ===== AUTH MODULE INTERFACES =====

    // IAuthReadDbContext implementation
    IQueryable<RefreshToken> IAuthReadDbContext.RefreshTokens => RefreshTokens.AsQueryable().AsNoTracking();
    IQueryable<AuthUser> IAuthReadDbContext.Users => Users.AsQueryable().AsNoTracking();
    IQueryable<UserPreference> IAuthReadDbContext.UserPreferences => UserPreferences.AsQueryable().AsNoTracking();
    IQueryable<AuthRole> IAuthReadDbContext.Roles => Roles.AsQueryable().AsNoTracking();
    IQueryable<AuthUserRole> IAuthReadDbContext.UserRoles => UserRoles.AsQueryable().AsNoTracking();
    IQueryable<Permission> IAuthReadDbContext.Permissions => Permissions.AsQueryable().AsNoTracking();
    IQueryable<RolePermission> IAuthReadDbContext.RolePermissions => RolePermissions.AsQueryable().AsNoTracking();
    IQueryable<Department> IAuthReadDbContext.Departments => Departments.AsQueryable().AsNoTracking();

    // IAuthWriteDbContext implementation
    DbSet<RefreshToken> IAuthWriteDbContext.RefreshTokens => RefreshTokens;
    DbSet<AuthUser> IAuthWriteDbContext.Users => Users;
    DbSet<UserPreference> IAuthWriteDbContext.UserPreferences => UserPreferences;
    DbSet<AuthRole> IAuthWriteDbContext.Roles => Roles;
    DbSet<AuthUserRole> IAuthWriteDbContext.UserRoles => UserRoles;
    DbSet<Permission> IAuthWriteDbContext.Permissions => Permissions;
    DbSet<RolePermission> IAuthWriteDbContext.RolePermissions => RolePermissions;
    DbSet<Department> IAuthWriteDbContext.Departments => Departments;

    // ===== TENANT MODULE INTERFACES =====

    // ITenantReadDbContext implementation
    IQueryable<Tenant> ITenantReadDbContext.Tenants => Tenants.AsQueryable().AsNoTracking();
    IQueryable<SubscriptionPackage> ITenantReadDbContext.SubscriptionPackages => SubscriptionPackages.AsQueryable().AsNoTracking();
    IQueryable<TenantSubscription> ITenantReadDbContext.TenantSubscriptions => TenantSubscriptions.AsQueryable().AsNoTracking();
    IQueryable<PackageFeature> ITenantReadDbContext.PackageFeatures => PackageFeatures.AsQueryable().AsNoTracking();

    // ITenantWriteDbContext implementation
    DbSet<Tenant> ITenantWriteDbContext.Tenants => Tenants;
    DbSet<SubscriptionPackage> ITenantWriteDbContext.SubscriptionPackages => SubscriptionPackages;
    DbSet<TenantSubscription> ITenantWriteDbContext.TenantSubscriptions => TenantSubscriptions;
    DbSet<PackageFeature> ITenantWriteDbContext.PackageFeatures => PackageFeatures;

    // ===== HOTELS MODULE INTERFACES =====

    // IHotelsReadDbContext implementation
    IQueryable<Hotel> IHotelsReadDbContext.Hotels => Hotels.AsQueryable().AsNoTracking();
    IQueryable<Room> IHotelsReadDbContext.Rooms => Rooms.AsQueryable().AsNoTracking();

    // IHotelsWriteDbContext implementation
    DbSet<Hotel> IHotelsWriteDbContext.Hotels => Hotels;
    DbSet<Room> IHotelsWriteDbContext.Rooms => Rooms;

    // ===== RESTAURANT MODULE INTERFACES =====

    // IRestaurantReadDbContext implementation
    IQueryable<RoomixOS.Domain.Restaurant.Entities.Restaurant> IRestaurantReadDbContext.Restaurants => Restaurants.AsQueryable().AsNoTracking();
    IQueryable<Menu> IRestaurantReadDbContext.Menus => Menus.AsQueryable().AsNoTracking();
    IQueryable<MenuCategory> IRestaurantReadDbContext.MenuCategories => MenuCategories.AsQueryable().AsNoTracking();
    IQueryable<MenuItem> IRestaurantReadDbContext.MenuItems => MenuItems.AsQueryable().AsNoTracking();
    IQueryable<RestaurantOrder> IRestaurantReadDbContext.RestaurantOrders => RestaurantOrders.AsQueryable().AsNoTracking();
    IQueryable<RestaurantOrderItem> IRestaurantReadDbContext.RestaurantOrderItems => RestaurantOrderItems.AsQueryable().AsNoTracking();
    IQueryable<OrderStatusHistory> IRestaurantReadDbContext.OrderStatusHistories => OrderStatusHistories.AsQueryable().AsNoTracking();
    IQueryable<RestaurantEvent> IRestaurantReadDbContext.RestaurantEvents => RestaurantEvents.AsQueryable().AsNoTracking();
    IQueryable<RestaurantOrderFeedback> IRestaurantReadDbContext.RestaurantOrderFeedbacks => RestaurantOrderFeedbacks.AsQueryable().AsNoTracking();
    IQueryable<MenuChangeLog> IRestaurantReadDbContext.MenuChangeLogs => MenuChangeLogs.AsQueryable().AsNoTracking();
    IQueryable<InventoryEventLog> IRestaurantReadDbContext.InventoryEventLogs => InventoryEventLogs.AsQueryable().AsNoTracking();
    IQueryable<RestaurantDataRetentionPolicy> IRestaurantReadDbContext.RestaurantDataRetentionPolicies => RestaurantDataRetentionPolicies.AsQueryable().AsNoTracking();

    // IRestaurantWriteDbContext implementation
    DbSet<RoomixOS.Domain.Restaurant.Entities.Restaurant> IRestaurantWriteDbContext.Restaurants => Restaurants;
    DbSet<Menu> IRestaurantWriteDbContext.Menus => Menus;
    DbSet<MenuCategory> IRestaurantWriteDbContext.MenuCategories => MenuCategories;
    DbSet<MenuItem> IRestaurantWriteDbContext.MenuItems => MenuItems;
    DbSet<RestaurantOrder> IRestaurantWriteDbContext.RestaurantOrders => RestaurantOrders;
    DbSet<RestaurantOrderItem> IRestaurantWriteDbContext.RestaurantOrderItems => RestaurantOrderItems;
    DbSet<OrderStatusHistory> IRestaurantWriteDbContext.OrderStatusHistories => OrderStatusHistories;
    DbSet<RestaurantEvent> IRestaurantWriteDbContext.RestaurantEvents => RestaurantEvents;
    DbSet<RestaurantOrderFeedback> IRestaurantWriteDbContext.RestaurantOrderFeedbacks => RestaurantOrderFeedbacks;
    DbSet<MenuChangeLog> IRestaurantWriteDbContext.MenuChangeLogs => MenuChangeLogs;
    DbSet<InventoryEventLog> IRestaurantWriteDbContext.InventoryEventLogs => InventoryEventLogs;
    DbSet<RestaurantDataRetentionPolicy> IRestaurantWriteDbContext.RestaurantDataRetentionPolicies => RestaurantDataRetentionPolicies;

    // ===== GUEST EXPERIENCE MODULE INTERFACES =====

    // IGuestExperienceReadDbContext implementation
    IQueryable<Guest> IGuestExperienceReadDbContext.Guests => Guests.AsQueryable().AsNoTracking();
    IQueryable<GuestLoginSession> IGuestExperienceReadDbContext.GuestLoginSessions => GuestLoginSessions.AsQueryable().AsNoTracking();
    IQueryable<QRAccess> IGuestExperienceReadDbContext.QRAccess => QRAccess.AsQueryable().AsNoTracking();
    IQueryable<QRScanLog> IGuestExperienceReadDbContext.QRScanLogs => QRScanLogs.AsQueryable().AsNoTracking();
    IQueryable<PinResetLog> IGuestExperienceReadDbContext.PinResetLogs => PinResetLogs.AsQueryable().AsNoTracking();
    IQueryable<ServiceRequest> IGuestExperienceReadDbContext.ServiceRequests => ServiceRequests.AsQueryable().AsNoTracking();
    IQueryable<ServiceRequestUpdate> IGuestExperienceReadDbContext.ServiceRequestUpdates => ServiceRequestUpdates.AsQueryable().AsNoTracking();
    IQueryable<GuestCart> IGuestExperienceReadDbContext.GuestCarts => GuestCarts.AsQueryable().AsNoTracking();
    IQueryable<GuestCartItem> IGuestExperienceReadDbContext.GuestCartItems => GuestCartItems.AsQueryable().AsNoTracking();

    // IGuestExperienceWriteDbContext implementation
    DbSet<Guest> IGuestExperienceWriteDbContext.Guests => Guests;
    DbSet<GuestLoginSession> IGuestExperienceWriteDbContext.GuestLoginSessions => GuestLoginSessions;
    DbSet<QRAccess> IGuestExperienceWriteDbContext.QRAccess => QRAccess;
    DbSet<QRScanLog> IGuestExperienceWriteDbContext.QRScanLogs => QRScanLogs;
    DbSet<PinResetLog> IGuestExperienceWriteDbContext.PinResetLogs => PinResetLogs;
    DbSet<ServiceRequest> IGuestExperienceWriteDbContext.ServiceRequests => ServiceRequests;
    DbSet<ServiceRequestUpdate> IGuestExperienceWriteDbContext.ServiceRequestUpdates => ServiceRequestUpdates;
    DbSet<GuestCart> IGuestExperienceWriteDbContext.GuestCarts => GuestCarts;
    DbSet<GuestCartItem> IGuestExperienceWriteDbContext.GuestCartItems => GuestCartItems;

    // ===== NOTIFICATION MODULE INTERFACES =====

    // INotificationReadDbContext implementation
    IQueryable<Notification> INotificationReadDbContext.Notifications => Notifications.AsQueryable().AsNoTracking();
    IQueryable<NotificationTemplate> INotificationReadDbContext.NotificationTemplates => NotificationTemplates.AsQueryable().AsNoTracking();

    // INotificationWriteDbContext implementation
    DbSet<Notification> INotificationWriteDbContext.Notifications => Notifications;
    DbSet<NotificationTemplate> INotificationWriteDbContext.NotificationTemplates => NotificationTemplates;

    // ===== ASSET MODULE INTERFACES =====

    // IAssetReadDbContext implementation
    IQueryable<Asset> IAssetReadDbContext.Assets => Assets.AsQueryable().AsNoTracking();

    // IAssetWriteDbContext implementation
    DbSet<Asset> IAssetWriteDbContext.Assets => Assets;

    // ===== SPA MODULE INTERFACES =====

    // ISpaReadDbContext implementation
    IQueryable<SpaTreatment> ISpaReadDbContext.SpaTreatments => SpaTreatments.AsQueryable().AsNoTracking();
    IQueryable<Therapist> ISpaReadDbContext.Therapists => Therapists.AsQueryable().AsNoTracking();
    IQueryable<SpaAppointment> ISpaReadDbContext.SpaAppointments => SpaAppointments.AsQueryable().AsNoTracking();
    IQueryable<TherapistSchedule> ISpaReadDbContext.TherapistSchedules => TherapistSchedules.AsQueryable().AsNoTracking();
    IQueryable<SpaTreatmentVariant> ISpaReadDbContext.SpaTreatmentVariants => SpaTreatmentVariants.AsQueryable().AsNoTracking();
    IQueryable<SpaDayCapacity> ISpaReadDbContext.SpaDayCapacities => SpaDayCapacities.AsQueryable().AsNoTracking();
    IQueryable<SpaAppointmentAssignment> ISpaReadDbContext.SpaAppointmentAssignments => SpaAppointmentAssignments.AsQueryable().AsNoTracking();
    IQueryable<SpaSettings> ISpaReadDbContext.SpaSettings => SpaSettings.AsQueryable().AsNoTracking();

    // ISpaWriteDbContext implementation
    DbSet<SpaTreatment> ISpaWriteDbContext.SpaTreatments => SpaTreatments;
    DbSet<Therapist> ISpaWriteDbContext.Therapists => Therapists;
    DbSet<SpaAppointment> ISpaWriteDbContext.SpaAppointments => SpaAppointments;
    DbSet<TherapistSchedule> ISpaWriteDbContext.TherapistSchedules => TherapistSchedules;
    DbSet<SpaTreatmentVariant> ISpaWriteDbContext.SpaTreatmentVariants => SpaTreatmentVariants;
    DbSet<SpaDayCapacity> ISpaWriteDbContext.SpaDayCapacities => SpaDayCapacities;
    DbSet<SpaAppointmentAssignment> ISpaWriteDbContext.SpaAppointmentAssignments => SpaAppointmentAssignments;
    DbSet<SpaSettings> ISpaWriteDbContext.SpaSettings => SpaSettings;

    // ===== HOUSEKEEPING MODULE INTERFACES =====

    // IHousekeepingReadDbContext implementation
    IQueryable<HousekeepingRequest> IHousekeepingReadDbContext.HousekeepingRequests => HousekeepingRequests.AsQueryable().AsNoTracking();
    IQueryable<CleaningTask> IHousekeepingReadDbContext.CleaningTasks => CleaningTasks.AsQueryable().AsNoTracking();
    IQueryable<AmenityRequest> IHousekeepingReadDbContext.AmenityRequests => AmenityRequests.AsQueryable().AsNoTracking();
    IQueryable<HousekeepingRequestStatusLog> IHousekeepingReadDbContext.StatusLogs => HousekeepingRequestStatusLogs.AsQueryable().AsNoTracking();

    // IHousekeepingWriteDbContext implementation
    DbSet<HousekeepingRequest> IHousekeepingWriteDbContext.HousekeepingRequests => HousekeepingRequests;
    DbSet<CleaningTask> IHousekeepingWriteDbContext.CleaningTasks => CleaningTasks;
    DbSet<AmenityRequest> IHousekeepingWriteDbContext.AmenityRequests => AmenityRequests;
    DbSet<HousekeepingRequestStatusLog> IHousekeepingWriteDbContext.StatusLogs => HousekeepingRequestStatusLogs;

    // ===== TRANSPORT MODULE INTERFACES =====

    // ITransportReadDbContext implementation
    IQueryable<TransportRequest> ITransportReadDbContext.TransportRequests => TransportRequests.AsQueryable().AsNoTracking();

    // ITransportWriteDbContext implementation
    DbSet<TransportRequest> ITransportWriteDbContext.TransportRequests => TransportRequests;

    // ===== MAINTENANCE MODULE INTERFACES =====

    // IMaintenanceReadDbContext implementation
    IQueryable<MaintenanceRequest> IMaintenanceReadDbContext.MaintenanceRequests => MaintenanceRequests.AsQueryable().AsNoTracking();

    // IMaintenanceWriteDbContext implementation
    DbSet<MaintenanceRequest> IMaintenanceWriteDbContext.MaintenanceRequests => MaintenanceRequests;

    // ===== LAUNDRY MODULE INTERFACES =====

    // ILaundryReadDbContext implementation
    IQueryable<LaundryRequest> ILaundryReadDbContext.LaundryRequests => LaundryRequests.AsQueryable().AsNoTracking();
    IQueryable<LaundryItem> ILaundryReadDbContext.LaundryItems => LaundryItems.AsQueryable().AsNoTracking();
    IQueryable<LaundryProcessingLog> ILaundryReadDbContext.LaundryProcessingLogs => LaundryProcessingLogs.AsQueryable().AsNoTracking();

    // ILaundryWriteDbContext implementation
    DbSet<LaundryRequest> ILaundryWriteDbContext.LaundryRequests => LaundryRequests;
    DbSet<LaundryItem> ILaundryWriteDbContext.LaundryItems => LaundryItems;
    DbSet<LaundryProcessingLog> ILaundryWriteDbContext.LaundryProcessingLogs => LaundryProcessingLogs;

    // ===== BASE WRITE CONTEXT IMPLEMENTATIONS =====

    // IBaseWriteDbContext implementation - shared by all write contexts
    Task<int> IBaseWriteDbContext.SaveChangesAsync(CancellationToken cancellationToken)
    {
        return SaveChangesAsync(cancellationToken);
    }

    int IBaseWriteDbContext.SaveChanges()
    {
        return SaveChanges();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply configurations for all modules using extension method
        modelBuilder.ApplyEntityConfigurations();

        // Apply combined tenant isolation + soft delete query filters using extension method
        // Note: Soft delete filters are now combined with tenant filters since EF Core only allows one query filter per entity
        modelBuilder.ApplyQueryFilters(this);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Update audit fields using extension method
        ChangeTracker.UpdateAuditFields(_currentUserContext.UserId, _currentUserContext.TenantId);
        return await base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        // Update audit fields using extension method
        ChangeTracker.UpdateAuditFields(_currentUserContext.UserId, _currentUserContext.TenantId);
        return base.SaveChanges();
    }
}
