using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Infrastructure.Data.Contexts;

namespace RoomixOS.Infrastructure.Data.Seeders;

/// <summary>
/// Seeds the database with all required permissions for RoomixOS
/// </summary>
public static class PermissionsSeeder
{
    /// <summary>
    /// Seeds all permissions into the database
    /// </summary>
    public static async Task SeedAsync(RoomixDbContext context, ILogger logger)
    {
        logger.LogInformation("Starting permissions seeding...");

        var permissions = GetAllPermissions();

        foreach (var permission in permissions)
        {
            var existingPermission = await context.Permissions
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.Resource == permission.Resource && p.Action == permission.Action);

            if (existingPermission == null)
            {
                await context.Permissions.AddAsync(permission);
                logger.LogInformation("Added permission: {Resource}.{Action}", permission.Resource, permission.Action);
            }
            else
            {
                // Update description if changed
                if (existingPermission.Description != permission.Description)
                {
                    existingPermission.Description = permission.Description;
                    existingPermission.UpdatedAt = DateTime.UtcNow;
                    logger.LogInformation("Updated permission: {Resource}.{Action}", permission.Resource, permission.Action);
                }
            }
        }

        await context.SaveChangesAsync();
        logger.LogInformation("Permissions seeding completed. Total permissions: {Count}", permissions.Count);
    }

    /// <summary>
    /// Gets all permissions for the RoomixOS system
    /// </summary>
    private static List<Permission> GetAllPermissions()
    {
        var permissions = new List<Permission>();
        var systemUserId = Guid.Empty; // System user ID
        var now = DateTime.UtcNow;

        // Auth Module Permissions
        permissions.AddRange(CreateResourcePermissions("Users", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View user information and list users" },
            { "Create", "Create new user accounts" },
            { "Update", "Edit user information and profiles" },
            { "Delete", "Deactivate or delete user accounts" },
            { "ResetPassword", "Reset user passwords" },
            { "ChangeStatus", "Activate or deactivate user accounts" },
            { "ViewSensitive", "View sensitive user information (emails, phone numbers)" },
            { "ManageRoles", "Assign and manage user roles" }
        }));

        permissions.AddRange(CreateResourcePermissions("Roles", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View roles and role information" },
            { "Create", "Create new roles" },
            { "Update", "Edit role information" },
            { "Delete", "Delete roles" },
            { "AssignUsers", "Assign roles to users" },
            { "ManagePermissions", "Add or remove permissions from roles" }
        }));

        permissions.AddRange(CreateResourcePermissions("Permissions", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View available permissions" },
            { "Create", "Create new permissions" },
            { "Update", "Edit permission information" },
            { "Delete", "Delete permissions" },
            { "Assign", "Assign permissions to roles" },
            { "Revoke", "Remove permissions from roles" }
        }));

        // Tenant Module Permissions
        permissions.AddRange(CreateResourcePermissions("Tenants", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View tenant information" },
            { "Create", "Create new tenants" },
            { "Update", "Edit tenant information" },
            { "Delete", "Delete tenants" },
            { "ManageSettings", "Configure tenant settings" },
            { "ViewBilling", "View tenant billing information" },
            { "ManageBilling", "Edit tenant billing information" }
        }));

        permissions.AddRange(CreateResourcePermissions("Rooms", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View room information and listings" },
            { "Create", "Add new rooms" },
            { "Update", "Edit room information" },
            { "Delete", "Remove rooms" },
            { "ChangeStatus", "Update room status (available, occupied, maintenance)" },
            { "ViewOccupancy", "View room occupancy data" },
            { "ManagePricing", "Set and modify room pricing" },
            { "CheckIn", "Check guests into rooms" },
            { "CheckOut", "Check guests out of rooms" }
        }));

        // Hotel Module Permissions
        permissions.AddRange(CreateResourcePermissions("Hotels", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View hotel information" },
            { "Create", "Add new hotels" },
            { "Update", "Edit hotel information" },
            { "Delete", "Remove hotels" },
            { "ChangeStatus", "Activate or deactivate hotels" },
            { "ManageSettings", "Configure hotel settings" },
            { "ViewFinancials", "View hotel financial data" },
            { "ManageFinancials", "Edit hotel financial data" },
            { "TransferOwnership", "Transfer hotel ownership" },
            { "Relocate", "Change hotel location" }
        }));

        // Staff Module Permissions
        permissions.AddRange(CreateResourcePermissions("Staff", systemUserId, now, new Dictionary<string, string>
        {
            { "Read", "View staff information" },
            { "Create", "Add new staff members" },
            { "Update", "Edit staff information" },
            { "Delete", "Remove staff members" },
            { "ManageSchedule", "Create and edit staff schedules" },
            { "ViewPayroll", "View payroll information" },
            { "ManagePayroll", "Edit payroll information" },
            { "ViewPerformance", "View staff performance data" },
            { "ManagePerformance", "Edit staff performance reviews" },
            { "HighSalaryApproval", "Approve high salary positions" }
        }));

        permissions.AddRange(CreateResourcePermissions("Department", systemUserId, now, new Dictionary<string, string>
        {
            { "Read", "View department information" },
            { "Create", "Add new departments" },
            { "Update", "Edit department information" },
            { "Delete", "Remove departments" },
            { "ManageBudget", "Set and modify department budgets" },
            { "AssignStaff", "Assign staff to departments" }
        }));

        // Guest Experience Module Permissions
        permissions.AddRange(CreateResourcePermissions("GuestExperience", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View guest experience data and QR codes" },
            { "Manage", "Manage guest experience, QR codes, and guest services" },
            { "Read", "View guest service requests" },
            { "Create", "Create service requests" },
            { "Update", "Edit service requests" },
            { "Delete", "Cancel service requests" },
            { "Assign", "Assign requests to staff" },
            { "Complete", "Mark requests as completed" },
            { "ViewHistory", "View service history" }
        }));

        // Spa Appointments (Guest) Permissions
        permissions.AddRange(CreateResourcePermissions("SpaAppointments", systemUserId, now, new Dictionary<string, string>
        {
            { "ViewOwn", "View guest's own spa appointments" },
            { "Create", "Create spa appointments as guest" },
            { "UpdateOwn", "Update guest's own spa appointments" },
            { "CancelOwn", "Cancel guest's own spa appointments" }
        }));

        permissions.AddRange(CreateResourcePermissions("Order", systemUserId, now, new Dictionary<string, string>
        {
            { "Read", "View orders" },
            { "Create", "Create new orders" },
            { "Update", "Edit orders" },
            { "Delete", "Cancel orders" },
            { "Process", "Process orders" },
            { "ViewHistory", "View order history" },
            { "RefundApproval", "Approve refunds" }
        }));

        // Finance Module Permissions
        permissions.AddRange(CreateResourcePermissions("Finance", systemUserId, now, new Dictionary<string, string>
        {
            { "Read", "View financial reports" },
            { "Create", "Create financial records" },
            { "Update", "Edit financial records" },
            { "Delete", "Delete financial records" },
            { "Approve", "Approve financial transactions" },
            { "LargeBudgetApproval", "Approve large budget changes" },
            { "ViewSensitive", "View sensitive financial data" },
            { "Audit", "Access audit trails and logs" }
        }));

        // Subscription Module Permissions
        permissions.AddRange(CreateResourcePermissions("Subscription", systemUserId, now, new Dictionary<string, string>
        {
            { "Read", "View subscription information" },
            { "Create", "Create subscriptions" },
            { "Update", "Edit subscription details" },
            { "Delete", "Cancel subscriptions" },
            { "ManageFeatures", "Enable or disable subscription features" },
            { "ViewUsage", "View subscription usage statistics" },
            { "ProcessPayment", "Process subscription payments" }
        }));

        // Notification Module Permissions
        permissions.AddRange(CreateResourcePermissions("Notification", systemUserId, now, new Dictionary<string, string>
        {
            { "Read", "View notifications" },
            { "Create", "Create notifications" },
            { "Update", "Edit notifications" },
            { "Delete", "Delete notifications" },
            { "Send", "Send notifications to users" },
            { "ManageTemplates", "Manage notification templates" },
            { "ViewHistory", "View notification history" }
        }));

        // Analytics & Reporting Permissions
        permissions.AddRange(CreateResourcePermissions("Analytics", systemUserId, now, new Dictionary<string, string>
        {
            { "Read", "View analytics and reports" },
            { "Export", "Export reports and data" },
            { "Advanced", "Access advanced analytics features" },
            { "RealTime", "View real-time analytics" },
            { "Custom", "Create custom reports" }
        }));

        // System Administration Permissions
        permissions.AddRange(CreateResourcePermissions("System", systemUserId, now, new Dictionary<string, string>
        {
            { "Read", "View system information" },
            { "Configure", "Configure system settings" },
            { "Backup", "Perform system backups" },
            { "Restore", "Restore from backups" },
            { "Maintenance", "Perform system maintenance" },
            { "ViewLogs", "View system logs" },
            { "ManageLogs", "Manage and delete logs" }
        }));

        // Spa Module Permissions
        permissions.AddRange(CreateResourcePermissions("Spa", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View spa treatments, therapists, rooms, and availability" },
            { "Create", "Create spa appointments and resources" },
            { "Update", "Update spa appointments and resources" },
            { "Delete", "Delete/cancel spa appointments and resources" },
            { "Manage", "Manage spa configurations and schedules" }
        }));

        // Housekeeping Module Permissions
        permissions.AddRange(CreateResourcePermissions("Housekeeping", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View housekeeping requests and dashboard" },
            { "Create", "Create housekeeping requests" },
            { "Update", "Update request status and details" },
            { "Delete", "Cancel or delete requests" },
            { "Cancel", "Cancel pending housekeeping requests" },
            { "Assign", "Assign staff to requests" },
            { "Complete", "Mark requests as completed" },
            { "Feedback", "Submit feedback for completed requests" },
            { "Manage", "Full housekeeping management" }
        }));

        // Transport Module Permissions
        permissions.AddRange(CreateResourcePermissions("Transport", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View own transport assignments" },
            { "ViewAll", "View all transport requests (Manager only)" },
            { "Create", "Create transport requests" },
            { "Assign", "Assign drivers to requests (Manager only)" },
            { "Accept", "Accept and self-assign requests" },
            { "UpdateStatus", "Update request status" },
            { "Complete", "Mark requests as completed" },
            { "Cancel", "Cancel transport requests" },
            { "Feedback", "Submit feedback for completed requests" },
            { "Manage", "Full transport management (Manager only)" }
        }));

        // Maintenance Module Permissions
        permissions.AddRange(CreateResourcePermissions("Maintenance", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View maintenance requests and dashboard" },
            { "Create", "Create maintenance requests" },
            { "Update", "Update request status and details" },
            { "Assign", "Assign staff to maintenance requests" },
            { "Accept", "Accept and self-assign maintenance requests" },
            { "Complete", "Mark maintenance requests as completed" },
            { "Cancel", "Cancel pending maintenance requests" },
            { "Feedback", "Submit feedback for completed maintenance requests" },
            { "Manage", "Full maintenance management" }
        }));

        // Laundry Module Permissions
        permissions.AddRange(CreateResourcePermissions("Laundry", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View laundry requests and dashboard" },
            { "Create", "Create laundry requests" },
            { "Update", "Update request status and details" },
            { "UpdateStatus", "Update laundry request status" },
            { "Assign", "Assign staff to laundry requests" },
            { "Accept", "Accept and self-assign laundry requests" },
            { "Complete", "Mark laundry requests as completed" },
            { "Cancel", "Cancel pending laundry requests" },
            { "Feedback", "Submit feedback for completed laundry requests" },
            { "ConfirmDelivery", "Confirm delivery with guest signature" },
            { "Manage", "Full laundry management" }
        }));

        // Restaurant Module Permissions - Unified approach with all actions
        permissions.AddRange(CreateResourcePermissions("Restaurants", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View restaurant information and listings" },
            { "Create", "Create new restaurants" },
            { "Update", "Edit restaurant information and settings" },
            { "Delete", "Remove restaurants" },
            { "ChangeStatus", "Activate or deactivate restaurants" },
            { "ManageSettings", "Configure restaurant-specific settings" },
            { "Manage", "Manage restaurant operations" },
            { "Orders", "Manage restaurant orders" },
            { "Kitchen", "Access kitchen operations" },
            { "Delivery", "Access delivery operations" },
            { "Analytics", "View restaurant analytics" }
        }));

        permissions.AddRange(CreateResourcePermissions("Menus", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View restaurant menus and menu information" },
            { "Create", "Create new menus" },
            { "Update", "Edit menu information and settings" },
            { "Delete", "Remove menus" },
            { "ChangeStatus", "Activate or deactivate menus" },
            { "ManageAvailability", "Set menu availability times and days" }
        }));

        permissions.AddRange(CreateResourcePermissions("MenuCategories", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View menu categories" },
            { "Create", "Create new menu categories" },
            { "Update", "Edit menu category information" },
            { "Delete", "Remove menu categories" },
            { "Reorder", "Change display order of categories" }
        }));

        permissions.AddRange(CreateResourcePermissions("MenuItems", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View menu items and details" },
            { "Create", "Create new menu items" },
            { "Update", "Edit menu item information and pricing" },
            { "Delete", "Remove menu items" },
            { "ManagePricing", "Set and modify item pricing" },
            { "ManageAvailability", "Set item availability status" },
            { "Reorder", "Change display order of items" }
        }));

        permissions.AddRange(CreateResourcePermissions("Kitchen", systemUserId, now, new Dictionary<string, string>
        {
            { "View", "View kitchen orders and order queue" },
            { "ProcessOrders", "Process and update order status" },
            { "ViewOrderDetails", "View detailed order information" },
            { "UpdateOrderStatus", "Update order preparation status" },
            { "ManageQueue", "Manage kitchen order queue" }
        }));

        // API Access Permissions
        permissions.AddRange(CreateResourcePermissions("Api", systemUserId, now, new Dictionary<string, string>
        {
            { "Read", "Read access to API endpoints" },
            { "Write", "Write access to API endpoints" },
            { "Admin", "Administrative API access" },
            { "External", "Access for external integrations" },
            { "Webhook", "Manage webhooks and callbacks" }
        }));

        return permissions;
    }

    /// <summary>
    /// Creates permissions for a specific resource
    /// </summary>
    private static List<Permission> CreateResourcePermissions(
        string resource,
        Guid userId,
        DateTime now,
        Dictionary<string, string> actionsWithDescriptions)
    {
        var permissions = new List<Permission>();

        foreach (var (action, description) in actionsWithDescriptions)
        {
            permissions.Add(new Permission
            {
                Id = Guid.NewGuid(),
                Name = $"{resource}.{action}",
                Resource = resource,
                Action = action,
                Description = description,
                CreatedAt = now,
                UpdatedAt = now,
                CreatedBy = userId,
                UpdatedBy = userId
            });
        }

        return permissions;
    }
}
