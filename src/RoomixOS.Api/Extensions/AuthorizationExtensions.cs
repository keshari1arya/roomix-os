using Microsoft.AspNetCore.Authorization;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.Infrastructure.Authorization;

namespace RoomixOS.Api.Extensions;

/// <summary>
/// Extension methods for configuring authorization policies
/// </summary>
public static class AuthorizationExtensions
{
    /// <summary>
    /// Adds feature gate policy to authorization options
    /// </summary>
    /// <param name="options">Authorization options</param>
    /// <param name="policyName">Name of the policy</param>
    /// <param name="featureType">Required feature type</param>
    public static void AddFeatureGatePolicy(this AuthorizationOptions options, string policyName, FeatureType featureType)
    {
        options.AddPolicy(policyName, policy => policy.Requirements.Add(new FeatureGateRequirement(featureType)));
    }

    /// <summary>
    /// Configures all authorization policies for the application
    /// </summary>
    /// <param name="options">Authorization options to configure</param>
    public static void ConfigureAuthorizationPolicies(this AuthorizationOptions options)
    {
        // Add feature gate policies
        options.AddFeatureGatePolicy("RestaurantServices", FeatureType.RestaurantServices);
        options.AddFeatureGatePolicy("SpaServices", FeatureType.SpaServices);
        options.AddFeatureGatePolicy("TransportServices", FeatureType.TransportServices);
        options.AddFeatureGatePolicy("HousekeepingServices", FeatureType.HousekeepingServices);
        options.AddFeatureGatePolicy("MaintenanceServices", FeatureType.MaintenanceServices);
        options.AddFeatureGatePolicy("LaundryServices", FeatureType.LaundryServices);
        options.AddFeatureGatePolicy("MinibarServices", FeatureType.MinibarServices);
        options.AddFeatureGatePolicy("AdvancedAnalytics", FeatureType.AdvancedAnalytics);
        options.AddFeatureGatePolicy("MultiHotelManagement", FeatureType.MultiHotelManagement);
        options.AddFeatureGatePolicy("ApiAccess", FeatureType.ApiAccess);

        // Configure permission-based policies
        options.ConfigurePermissionPolicies();

        // Configure composite policies
        options.ConfigureCompositePolicies();
    }

    /// <summary>
    /// Configures permission-based authorization policies
    /// </summary>
    /// <param name="options">Authorization options to configure</param>
    private static void ConfigurePermissionPolicies(this AuthorizationOptions options)
    {
        // User Management Policies
        options.AddPolicy("Permission.Users.View", p => p.Requirements.Add(new PermissionRequirement("Users", "View")));
        options.AddPolicy("Permission.Users.Create", p => p.Requirements.Add(new PermissionRequirement("Users", "Create")));
        options.AddPolicy("Permission.Users.Update", p => p.Requirements.Add(new PermissionRequirement("Users", "Update")));
        options.AddPolicy("Permission.Users.Delete", p => p.Requirements.Add(new PermissionRequirement("Users", "Delete")));
        options.AddPolicy("Permission.Users.ManageRoles", p => p.Requirements.Add(new PermissionRequirement("Users", "ManageRoles")));

        // Role Management Policies
        options.AddPolicy("Permission.Roles.View", p => p.Requirements.Add(new PermissionRequirement("Roles", "View")));
        options.AddPolicy("Permission.Roles.Create", p => p.Requirements.Add(new PermissionRequirement("Roles", "Create")));
        options.AddPolicy("Permission.Roles.Update", p => p.Requirements.Add(new PermissionRequirement("Roles", "Update")));
        options.AddPolicy("Permission.Roles.Delete", p => p.Requirements.Add(new PermissionRequirement("Roles", "Delete")));
        options.AddPolicy("Permission.Roles.ManagePermissions", p => p.Requirements.Add(new PermissionRequirement("Roles", "ManagePermissions")));

        // Permission Management Policies
        options.AddPolicy("Permission.Permissions.View", p => p.Requirements.Add(new PermissionRequirement("Permissions", "View")));
        options.AddPolicy("Permission.Permissions.Create", p => p.Requirements.Add(new PermissionRequirement("Permissions", "Create")));
        options.AddPolicy("Permission.Permissions.Update", p => p.Requirements.Add(new PermissionRequirement("Permissions", "Update")));
        options.AddPolicy("Permission.Permissions.Delete", p => p.Requirements.Add(new PermissionRequirement("Permissions", "Delete")));

        // Tenant Management Policies
        options.AddPolicy("Permission.Tenants.View", p => p.Requirements.Add(new PermissionRequirement("Tenants", "View")));
        options.AddPolicy("Permission.Tenants.Create", p => p.Requirements.Add(new PermissionRequirement("Tenants", "Create")));
        options.AddPolicy("Permission.Tenants.Update", p => p.Requirements.Add(new PermissionRequirement("Tenants", "Update")));
        options.AddPolicy("Permission.Tenants.Delete", p => p.Requirements.Add(new PermissionRequirement("Tenants", "Delete")));
        options.AddPolicy("Permission.Tenants.Manage", p => p.Requirements.Add(new PermissionRequirement("Tenants", "Manage")));

        // Hotel Management Policies
        options.AddPolicy("Permission.Hotels.View", p => p.Requirements.Add(new PermissionRequirement("Hotels", "View")));
        options.AddPolicy("Permission.Hotels.Create", p => p.Requirements.Add(new PermissionRequirement("Hotels", "Create")));
        options.AddPolicy("Permission.Hotels.Update", p => p.Requirements.Add(new PermissionRequirement("Hotels", "Update")));
        options.AddPolicy("Permission.Hotels.Delete", p => p.Requirements.Add(new PermissionRequirement("Hotels", "Delete")));
        options.AddPolicy("Permission.Hotels.Manage", p => p.Requirements.Add(new PermissionRequirement("Hotels", "Manage")));

        // Room Management Policies
        options.AddPolicy("Permission.Rooms.View", p => p.Requirements.Add(new PermissionRequirement("Rooms", "View")));
        options.AddPolicy("Permission.Rooms.Create", p => p.Requirements.Add(new PermissionRequirement("Rooms", "Create")));
        options.AddPolicy("Permission.Rooms.Update", p => p.Requirements.Add(new PermissionRequirement("Rooms", "Update")));
        options.AddPolicy("Permission.Rooms.Delete", p => p.Requirements.Add(new PermissionRequirement("Rooms", "Delete")));
        options.AddPolicy("Permission.Rooms.ChangeStatus", p => p.Requirements.Add(new PermissionRequirement("Rooms", "ChangeStatus")));
        options.AddPolicy("Permission.Rooms.ViewOccupancy", p => p.Requirements.Add(new PermissionRequirement("Rooms", "ViewOccupancy")));
        options.AddPolicy("Permission.Rooms.ManagePricing", p => p.Requirements.Add(new PermissionRequirement("Rooms", "ManagePricing")));
        options.AddPolicy("Permission.Rooms.CheckIn", p => p.Requirements.Add(new PermissionRequirement("Rooms", "CheckIn")));
        options.AddPolicy("Permission.Rooms.CheckOut", p => p.Requirements.Add(new PermissionRequirement("Rooms", "CheckOut")));

        // Dashboard Policies
        options.AddPolicy("Permission.Dashboard.View", p => p.Requirements.Add(new PermissionRequirement("Dashboard", "View")));

        // Reports Policies
        options.AddPolicy("Permission.Reports.View", p => p.Requirements.Add(new PermissionRequirement("Reports", "View")));
        options.AddPolicy("Permission.Reports.Export", p => p.Requirements.Add(new PermissionRequirement("Reports", "Export")));

        // Staff Management Policies
        options.AddPolicy("Permission.Staff.View", p => p.Requirements.Add(new PermissionRequirement("Staff", "View")));
        options.AddPolicy("Permission.Staff.Create", p => p.Requirements.Add(new PermissionRequirement("Staff", "Create")));
        options.AddPolicy("Permission.Staff.Update", p => p.Requirements.Add(new PermissionRequirement("Staff", "Update")));
        options.AddPolicy("Permission.Staff.Delete", p => p.Requirements.Add(new PermissionRequirement("Staff", "Delete")));
        options.AddPolicy("Permission.Staff.Manage", p => p.Requirements.Add(new PermissionRequirement("Staff", "Manage")));

        // Guest Experience Policies
        options.AddPolicy("Permission.GuestExperience.View", p => p.Requirements.Add(new PermissionRequirement("GuestExperience", "View")));
        options.AddPolicy("Permission.GuestExperience.Manage", p => p.Requirements.Add(new PermissionRequirement("GuestExperience", "Manage")));

        // Spa Policies
        options.AddPolicy("Permission.Spa.View", p => p.Requirements.Add(new PermissionRequirement("Spa", "View")));
        options.AddPolicy("Permission.Spa.Create", p => p.Requirements.Add(new PermissionRequirement("Spa", "Create")));
        options.AddPolicy("Permission.Spa.Update", p => p.Requirements.Add(new PermissionRequirement("Spa", "Update")));
        options.AddPolicy("Permission.Spa.Delete", p => p.Requirements.Add(new PermissionRequirement("Spa", "Delete")));
        options.AddPolicy("Permission.Spa.Manage", p => p.Requirements.Add(new PermissionRequirement("Spa", "Manage")));

        // SpaAppointments (Guest-scoped) Policies
        options.AddPolicy("Permission.SpaAppointments.ViewOwn", p => p.Requirements.Add(new PermissionRequirement("SpaAppointments", "ViewOwn")));
        options.AddPolicy("Permission.SpaAppointments.Create", p => p.Requirements.Add(new PermissionRequirement("SpaAppointments", "Create")));
        options.AddPolicy("Permission.SpaAppointments.UpdateOwn", p => p.Requirements.Add(new PermissionRequirement("SpaAppointments", "UpdateOwn")));
        options.AddPolicy("Permission.SpaAppointments.CancelOwn", p => p.Requirements.Add(new PermissionRequirement("SpaAppointments", "CancelOwn")));

        // Restaurant Policies (using plural form to match controller usage)
        options.AddPolicy("Permission.Restaurants.View", p => p.Requirements.Add(new PermissionRequirement("Restaurants", "View")));
        options.AddPolicy("Permission.Restaurants.Create", p => p.Requirements.Add(new PermissionRequirement("Restaurants", "Create")));
        options.AddPolicy("Permission.Restaurants.Update", p => p.Requirements.Add(new PermissionRequirement("Restaurants", "Update")));
        options.AddPolicy("Permission.Restaurants.Delete", p => p.Requirements.Add(new PermissionRequirement("Restaurants", "Delete")));
        options.AddPolicy("Permission.Restaurants.Manage", p => p.Requirements.Add(new PermissionRequirement("Restaurants", "Manage")));
        options.AddPolicy("Permission.Restaurants.Kitchen", p => p.Requirements.Add(new PermissionRequirement("Restaurants", "Kitchen")));
        options.AddPolicy("Permission.Restaurants.Delivery", p => p.Requirements.Add(new PermissionRequirement("Restaurants", "Delivery")));
        options.AddPolicy("Permission.Restaurants.Orders", p => p.Requirements.Add(new PermissionRequirement("Restaurants", "Orders")));

        // Menus Policies
        options.AddPolicy("Permission.Menus.View", p => p.Requirements.Add(new PermissionRequirement("Menus", "View")));
        options.AddPolicy("Permission.Menus.Create", p => p.Requirements.Add(new PermissionRequirement("Menus", "Create")));
        options.AddPolicy("Permission.Menus.Update", p => p.Requirements.Add(new PermissionRequirement("Menus", "Update")));
        options.AddPolicy("Permission.Menus.Delete", p => p.Requirements.Add(new PermissionRequirement("Menus", "Delete")));

        // Menu Categories Policies
        options.AddPolicy("Permission.MenuCategories.View", p => p.Requirements.Add(new PermissionRequirement("MenuCategories", "View")));
        options.AddPolicy("Permission.MenuCategories.Create", p => p.Requirements.Add(new PermissionRequirement("MenuCategories", "Create")));
        options.AddPolicy("Permission.MenuCategories.Update", p => p.Requirements.Add(new PermissionRequirement("MenuCategories", "Update")));
        options.AddPolicy("Permission.MenuCategories.Delete", p => p.Requirements.Add(new PermissionRequirement("MenuCategories", "Delete")));

        // Menu Items Policies
        options.AddPolicy("Permission.MenuItems.View", p => p.Requirements.Add(new PermissionRequirement("MenuItems", "View")));
        options.AddPolicy("Permission.MenuItems.Create", p => p.Requirements.Add(new PermissionRequirement("MenuItems", "Create")));
        options.AddPolicy("Permission.MenuItems.Update", p => p.Requirements.Add(new PermissionRequirement("MenuItems", "Update")));
        options.AddPolicy("Permission.MenuItems.Delete", p => p.Requirements.Add(new PermissionRequirement("MenuItems", "Delete")));

        // Kitchen Policies
        options.AddPolicy("Permission.Kitchen.View", p => p.Requirements.Add(new PermissionRequirement("Kitchen", "View")));
        options.AddPolicy("Permission.Kitchen.ManageQueue", p => p.Requirements.Add(new PermissionRequirement("Kitchen", "ManageQueue")));
        options.AddPolicy("Permission.Kitchen.UpdateStatus", p => p.Requirements.Add(new PermissionRequirement("Kitchen", "UpdateStatus")));
        options.AddPolicy("Permission.Kitchen.ViewReports", p => p.Requirements.Add(new PermissionRequirement("Kitchen", "ViewReports")));

        // Housekeeping Policies
        options.AddPolicy("Permission.Housekeeping.View", p => p.Requirements.Add(new PermissionRequirement("Housekeeping", "View")));
        options.AddPolicy("Permission.Housekeeping.Create", p => p.Requirements.Add(new PermissionRequirement("Housekeeping", "Create")));
        options.AddPolicy("Permission.Housekeeping.Update", p => p.Requirements.Add(new PermissionRequirement("Housekeeping", "Update")));
        options.AddPolicy("Permission.Housekeeping.Delete", p => p.Requirements.Add(new PermissionRequirement("Housekeeping", "Delete")));
        options.AddPolicy("Permission.Housekeeping.Assign", p => p.Requirements.Add(new PermissionRequirement("Housekeeping", "Assign")));
        options.AddPolicy("Permission.Housekeeping.Complete", p => p.Requirements.Add(new PermissionRequirement("Housekeeping", "Complete")));
        options.AddPolicy("Permission.Housekeeping.Cancel", p => p.Requirements.Add(new PermissionRequirement("Housekeeping", "Cancel")));
        options.AddPolicy("Permission.Housekeeping.Feedback", p => p.Requirements.Add(new PermissionRequirement("Housekeeping", "Feedback")));
        options.AddPolicy("Permission.Housekeeping.Manage", p => p.Requirements.Add(new PermissionRequirement("Housekeeping", "Manage")));

        // Transport Policies
        options.AddPolicy("Permission.Transport.View", p => p.Requirements.Add(new PermissionRequirement("Transport", "View")));
        options.AddPolicy("Permission.Transport.ViewAll", p => p.Requirements.Add(new PermissionRequirement("Transport", "ViewAll")));
        options.AddPolicy("Permission.Transport.Create", p => p.Requirements.Add(new PermissionRequirement("Transport", "Create")));
        options.AddPolicy("Permission.Transport.UpdateStatus", p => p.Requirements.Add(new PermissionRequirement("Transport", "UpdateStatus")));
        options.AddPolicy("Permission.Transport.Assign", p => p.Requirements.Add(new PermissionRequirement("Transport", "Assign")));
        options.AddPolicy("Permission.Transport.Complete", p => p.Requirements.Add(new PermissionRequirement("Transport", "Complete")));
        options.AddPolicy("Permission.Transport.Cancel", p => p.Requirements.Add(new PermissionRequirement("Transport", "Cancel")));
        options.AddPolicy("Permission.Transport.Feedback", p => p.Requirements.Add(new PermissionRequirement("Transport", "Feedback")));
        options.AddPolicy("Permission.Transport.Manage", p => p.Requirements.Add(new PermissionRequirement("Transport", "Manage")));

        // Maintenance Policies
        options.AddPolicy("Permission.Maintenance.View", p => p.Requirements.Add(new PermissionRequirement("Maintenance", "View")));
        options.AddPolicy("Permission.Maintenance.Create", p => p.Requirements.Add(new PermissionRequirement("Maintenance", "Create")));
        options.AddPolicy("Permission.Maintenance.Assign", p => p.Requirements.Add(new PermissionRequirement("Maintenance", "Assign")));
        options.AddPolicy("Permission.Maintenance.Accept", p => p.Requirements.Add(new PermissionRequirement("Maintenance", "Accept")));
        options.AddPolicy("Permission.Maintenance.Update", p => p.Requirements.Add(new PermissionRequirement("Maintenance", "Update")));
        options.AddPolicy("Permission.Maintenance.Complete", p => p.Requirements.Add(new PermissionRequirement("Maintenance", "Complete")));
        options.AddPolicy("Permission.Maintenance.Cancel", p => p.Requirements.Add(new PermissionRequirement("Maintenance", "Cancel")));
        options.AddPolicy("Permission.Maintenance.Feedback", p => p.Requirements.Add(new PermissionRequirement("Maintenance", "Feedback")));
        options.AddPolicy("Permission.Maintenance.Manage", p => p.Requirements.Add(new PermissionRequirement("Maintenance", "Manage")));

        // Laundry Policies
        options.AddPolicy("Permission.Laundry.View", p => p.Requirements.Add(new PermissionRequirement("Laundry", "View")));
        options.AddPolicy("Permission.Laundry.Create", p => p.Requirements.Add(new PermissionRequirement("Laundry", "Create")));
        options.AddPolicy("Permission.Laundry.Assign", p => p.Requirements.Add(new PermissionRequirement("Laundry", "Assign")));
        options.AddPolicy("Permission.Laundry.Accept", p => p.Requirements.Add(new PermissionRequirement("Laundry", "Accept")));
        options.AddPolicy("Permission.Laundry.Update", p => p.Requirements.Add(new PermissionRequirement("Laundry", "Update")));
        options.AddPolicy("Permission.Laundry.UpdateStatus", p => p.Requirements.Add(new PermissionRequirement("Laundry", "UpdateStatus")));
        options.AddPolicy("Permission.Laundry.Complete", p => p.Requirements.Add(new PermissionRequirement("Laundry", "Complete")));
        options.AddPolicy("Permission.Laundry.Cancel", p => p.Requirements.Add(new PermissionRequirement("Laundry", "Cancel")));
        options.AddPolicy("Permission.Laundry.Feedback", p => p.Requirements.Add(new PermissionRequirement("Laundry", "Feedback")));
        options.AddPolicy("Permission.Laundry.ConfirmDelivery", p => p.Requirements.Add(new PermissionRequirement("Laundry", "ConfirmDelivery")));
        options.AddPolicy("Permission.Laundry.Manage", p => p.Requirements.Add(new PermissionRequirement("Laundry", "Manage")));

        // This policy verifies the user is authenticated and has the "Guest" role via either role claim or role membership
        options.AddPolicy("GuestServices", p => p.RequireAssertion(ctx =>
            ctx.User?.Identity?.IsAuthenticated == true && (
                ctx.User.IsInRole("Guest") ||
                ctx.User.HasClaim(c => c.Type == "role" && c.Value == "Guest")
            )));
    }

    /// <summary>
    /// Configures composite authorization policies that require multiple permissions
    /// </summary>
    /// <param name="options">Authorization options to configure</param>
    private static void ConfigureCompositePolicies(this AuthorizationOptions options)
    {
        // Composite policies examples
        options.AddPolicy("RequireAllPermissions:Role.Manage", p => p.Requirements.Add(
            new MultiplePermissionRequirement(new[] { "Role.Create", "Role.Update", "Role.Delete" })));

        options.AddPolicy("RequireAnyPermission:Role.ReadOrManage", p => p.Requirements.Add(
            new AnyPermissionRequirement(new[] { "Role.Read", "Role.Create", "Role.Update", "Role.Delete" })));
    }
}
