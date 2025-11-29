using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Auth.Interfaces;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Infrastructure.Data.Contexts;
using System.Linq;

namespace RoomixOS.Infrastructure.Data.Seeders;

/// <summary>
/// Database seeder for initial system data
/// </summary>
public static class DatabaseSeeder
{
    /// <summary>
    /// Seeds the database with initial data
    /// </summary>
    public static async Task SeedAsync(IServiceProvider serviceProvider, ILogger logger)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RoomixDbContext>();
        var passwordHashingService = scope.ServiceProvider.GetRequiredService<IPasswordHashingService>();

        try
        {
            logger.LogInformation("Starting database seeding...");

            // Ensure database is created
            // await context.Database.EnsureCreatedAsync();
            await context.Database.MigrateAsync();

            var (systemTenantId, systemUserId) = await ResolveSystemContextAsync(context);

            // Seed departments first
            var departments = await SeedDepartmentsAsync(context, systemUserId, logger);

            // Seed permissions using PermissionsSeeder for single source of truth
            await PermissionsSeeder.SeedAsync(context, logger);
            var permissions = await context.Permissions.ToListAsync();

            // Seed roles
            var roles = await SeedRolesAsync(context, permissions, departments, systemUserId, logger);

            // Seed admin user
            await SeedAdminUserAsync(context, roles, passwordHashingService, systemTenantId, systemUserId, logger);

            // Seed subscription packages, features, and quotas
            await SubscriptionSeeder.SeedAsync(serviceProvider, logger);

            // Create demo subscription for system tenant
            await SubscriptionSeeder.SeedDemoSubscriptionAsync(serviceProvider, systemTenantId, logger);

            // All permissions have been seeded using PermissionsSeeder

            logger.LogInformation("Database seeding completed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }

    private static async Task<(Guid TenantId, Guid UserId)> ResolveSystemContextAsync(RoomixDbContext context)
    {
        const string adminEmail = "admin@roomixos.com";

        var existingAdmin = await context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email == adminEmail);

        if (existingAdmin != null)
        {
            var tenantId = existingAdmin.TenantId ?? Guid.Empty;

            if (tenantId == Guid.Empty)
            {
                var existingSubscriptionTenant = await context.TenantSubscriptions
                    .OrderByDescending(s => s.StartDate)
                    .Select(s => s.TenantId)
                    .FirstOrDefaultAsync();

                if (existingSubscriptionTenant != Guid.Empty)
                {
                    tenantId = existingSubscriptionTenant;
                }
            }

            if (tenantId == Guid.Empty)
            {
                tenantId = Guid.NewGuid();
            }

            return (tenantId, existingAdmin.Id);
        }

        return (Guid.NewGuid(), Guid.NewGuid());
    }


    private static async Task<List<Department>> SeedDepartmentsAsync(
        RoomixDbContext context,
        Guid userId,
        ILogger logger)
    {
        logger.LogInformation("Seeding departments...");

        var now = DateTime.UtcNow;
        var existingDepartments = await context.Departments.ToDictionaryAsync(d => d.Name);

        var departmentDefinitions = new List<Department>
        {
            new()
            {
                Name = "FrontDesk",
                DisplayName = "Front Desk",
                Description = "Guest services, check-in/check-out, reservations",
                Category = "GuestServices",
                Icon = "reception",
                Color = "#2196F3",
                IsActive = true,
                IsOperationalDepartment = true,
                RequiresSpecialPermissions = false,
                DisplayOrder = 1
            },
            new()
            {
                Name = "Housekeeping",
                DisplayName = "Housekeeping",
                Description = "Room cleaning, maintenance, housekeeping services",
                Category = "Operations",
                Icon = "cleaning",
                Color = "#4CAF50",
                IsActive = true,
                IsOperationalDepartment = true,
                RequiresSpecialPermissions = false,
                DisplayOrder = 2
            },
            new()
            {
                Name = "Restaurant",
                DisplayName = "Restaurant",
                Description = "Food & beverage service, kitchen operations",
                Category = "FoodService",
                Icon = "restaurant",
                Color = "#FF9800",
                IsActive = true,
                IsOperationalDepartment = true,
                RequiresSpecialPermissions = false,
                DisplayOrder = 3
            },
            new()
            {
                Name = "Maintenance",
                DisplayName = "Maintenance",
                Description = "Facility maintenance and repairs",
                Category = "Operations",
                Icon = "maintenance",
                Color = "#795548",
                IsActive = true,
                IsOperationalDepartment = true,
                RequiresSpecialPermissions = false,
                DisplayOrder = 4
            },
            new()
            {
                Name = "Spa",
                DisplayName = "Spa & Wellness",
                Description = "Spa services, wellness treatments",
                Category = "WellnessService",
                Icon = "spa",
                Color = "#E91E63",
                IsActive = true,
                IsOperationalDepartment = true,
                RequiresSpecialPermissions = false,
                DisplayOrder = 5
            },
            new()
            {
                Name = "Transport",
                DisplayName = "Transport",
                Description = "Guest transportation services",
                Category = "GuestServices",
                Icon = "transport",
                Color = "#9C27B0",
                IsActive = true,
                IsOperationalDepartment = true,
                RequiresSpecialPermissions = false,
                DisplayOrder = 6
            },
            new()
            {
                Name = "GuestExperience",
                DisplayName = "Guest Experience",
                Description = "Guest services and experience coordination",
                Category = "GuestServices",
                Icon = "guest_services",
                Color = "#00BCD4",
                IsActive = true,
                IsOperationalDepartment = true,
                RequiresSpecialPermissions = false,
                DisplayOrder = 7
            },
            new()
            {
                Name = "Laundry",
                DisplayName = "Laundry",
                Description = "Laundry services, washing, dry cleaning, and garment care",
                Category = "GuestServices",
                Icon = "laundry",
                Color = "#607D8B",
                IsActive = true,
                IsOperationalDepartment = true,
                RequiresSpecialPermissions = false,
                DisplayOrder = 8
            }
        };

        foreach (var definition in departmentDefinitions)
        {
            if (!existingDepartments.TryGetValue(definition.Name, out var department))
            {
                department = new Department
                {
                    Id = Guid.NewGuid(),
                    Name = definition.Name,
                    CreatedAt = now,
                    CreatedBy = userId
                };

                await context.Departments.AddAsync(department);
                existingDepartments[definition.Name] = department;
                logger.LogInformation("Added department {Department}", definition.Name);
            }

            department.DisplayName = definition.DisplayName;
            department.Description = definition.Description;
            department.Category = definition.Category;
            department.Icon = definition.Icon;
            department.Color = definition.Color;
            department.IsActive = definition.IsActive;
            department.IsOperationalDepartment = definition.IsOperationalDepartment;
            department.RequiresSpecialPermissions = definition.RequiresSpecialPermissions;
            department.DisplayOrder = definition.DisplayOrder;
            department.UpdatedAt = now;
            department.UpdatedBy = userId;
        }

        await context.SaveChangesAsync();

        logger.LogInformation("Seeded or updated {Count} departments", existingDepartments.Count);
        return existingDepartments.Values.OrderBy(d => d.DisplayOrder).ToList();
    }

    private static async Task<List<Role>> SeedRolesAsync(
        RoomixDbContext context,
        List<Permission> permissions,
        List<Department> departments,
        Guid userId,
        ILogger logger)
    {
        logger.LogInformation("Seeding roles...");

        var now = DateTime.UtcNow;
        var departmentLookup = departments.ToDictionary(d => d.Name, d => d.Id);

        var roleDefinitions = new List<RoleSeed>
        {
            new(RoleNames.SystemAdministrator, null, "System administrator with full access to all features", 1000, 0, true, "SystemAdministrator", AssignAllPermissions: true),
            new(RoleNames.TenantAdmin, null, "Tenant administrator for hotel chain group (Tenant) management", 2000, 1, true, "TenantAdmin", AssignAllPermissions: true),
            new(RoleNames.HotelAdmin, null, "Hotel administrator/manager for individual hotel management", 3000, 2, true, "HotelAdmin"),
            new(RoleNames.HotelManager, null, "Hotel manager for operational management within hotel, can manage department managers", 4000, 3, true, "HotelManager"),
            new(RoleNames.FrontDeskManager, "FrontDesk", "Front desk manager responsible for guest check-in/out and reservations", 5000, 4, true, "FrontDeskManager"),
            new(RoleNames.HousekeepingManager, "Housekeeping", "Housekeeping manager responsible for room cleaning coordination", 5000, 4, true, "HousekeepingManager"),
            new(RoleNames.RestaurantManager, "Restaurant", "Restaurant manager responsible for food & beverage operations", 5000, 4, true, "RestaurantManager"),
            new(RoleNames.TransportManager, "Transport", "Transport manager responsible for transport operations and driver coordination", 5000, 4, true, "Transport Manager"),
            new(RoleNames.FrontDeskAgent, "FrontDesk", "Front desk agent handling guest check-in/out and basic reservations", 6000, 5, true, "FrontDeskAgent"),
            new(RoleNames.HousekeepingStaff, "Housekeeping", "Housekeeping staff responsible for room cleaning and amenity restocking", 6000, 5, true, "HousekeepingStaff"),
            new(RoleNames.KitchenStaff, "Restaurant", "Kitchen staff responsible for food preparation and order fulfillment", 6000, 5, true, "KitchenStaff"),
            new(RoleNames.MaintenanceManager, "Maintenance", "Maintenance manager responsible for facility repairs and safety protocols", 5000, 4, true, "MaintenanceManager"),
            new(RoleNames.GuestExperienceManager, "GuestExperience", "Guest services manager responsible for guest experience and service coordination", 5000, 4, true, "GuestExperienceManager"),
            new(RoleNames.MaintenanceStaff, "Maintenance", "Maintenance staff responsible for facility maintenance and repairs", 6000, 5, true, "MaintenanceStaff"),
            new(RoleNames.TransportStaff, "Transport", "Transport staff responsible for guest transportation services", 6000, 5, true, "TransportStaff"),
            new(RoleNames.Driver, "Transport", "Driver responsible for guest transportation services", 6000, 5, true, "Driver"),
            new(RoleNames.SpaStaff, "Spa", "Spa staff responsible for spa treatments and guest services", 6000, 5, true, "SpaStaff"),
            new(RoleNames.SpaTherapist, "Spa", "Spa therapist providing treatments to guests", 6000, 5, true, "SpaStaff"),
            new(RoleNames.SpaCoordinatorReception, "Spa", "Spa coordinator/reception managing bookings and scheduling", 6000, 5, true, null),
            new(RoleNames.GuestExperienceStaff, "GuestExperience", "Guest experience staff responsible for guest services and coordination", 6000, 5, true, "GuestExperienceStaff"),
            new(RoleNames.SpaManager, "Spa", "Spa manager responsible for spa operations and treatment coordination", 5000, 4, true, "SpaManager"),
            new(RoleNames.LaundryManager, "Laundry", "Laundry manager responsible for laundry operations and staff coordination", 5000, 4, true, "LaundryManager"),
            new(RoleNames.LaundryStaff, "Laundry", "Laundry staff responsible for laundry processing and delivery", 6000, 5, true, "LaundryStaff"),
            new(RoleNames.NewUser, null, "Role assigned to newly registered users with basic access", 9000, 10, true, "NewUser"),
            new(RoleNames.Guest, null, "Guest role for temporary access to menu browsing", 10000, 11, true, "Guest")
        };

        var existingRoles = await context.Roles.ToDictionaryAsync(r => r.Name);
        var roles = new List<Role>();

        foreach (var definition in roleDefinitions)
        {
            Guid? departmentId = null;
            if (!string.IsNullOrWhiteSpace(definition.DepartmentName))
            {
                if (!departmentLookup.TryGetValue(definition.DepartmentName!, out var deptId))
                {
                    logger.LogWarning("Department {Department} not found for role {Role}", definition.DepartmentName, definition.Name);
                }
                else
                {
                    departmentId = deptId;
                }
            }

            if (!existingRoles.TryGetValue(definition.Name, out var role))
            {
                role = new Role
                {
                    Id = Guid.NewGuid(),
                    Name = definition.Name,
                    CreatedAt = now,
                    CreatedBy = userId
                };

                await context.Roles.AddAsync(role);
                existingRoles[definition.Name] = role;
                logger.LogInformation("Added role {RoleName}", definition.Name);
            }

            role.Description = definition.Description;
            role.IsSystemRole = definition.IsSystemRole;
            role.IsActive = true;
            role.DepartmentId = departmentId;
            role.HierarchyLevel = definition.HierarchyLevel;
            role.Priority = definition.Priority;
            role.UpdatedAt = now;
            role.UpdatedBy = userId;

            roles.Add(role);
        }

        await context.SaveChangesAsync();

        var existingRolePermissions = await context.RolePermissions
            .Select(rp => new { rp.RoleId, rp.PermissionId })
            .ToListAsync();
        var assignedPermissions = existingRolePermissions
            .Select(rp => (rp.RoleId, rp.PermissionId))
            .ToHashSet();

        foreach (var definition in roleDefinitions)
        {
            var role = existingRoles[definition.Name];

            IReadOnlyCollection<Permission> requiredPermissions = definition.AssignAllPermissions
                ? permissions
                : string.IsNullOrWhiteSpace(definition.PermissionKey)
                    ? Array.Empty<Permission>()
                    : GetPermissionsForRole(definition.PermissionKey, permissions);

            foreach (var permission in requiredPermissions)
            {
                if (assignedPermissions.Contains((role.Id, permission.Id)))
                {
                    continue;
                }

                await context.RolePermissions.AddAsync(new RolePermission
                {
                    Id = Guid.NewGuid(),
                    RoleId = role.Id,
                    PermissionId = permission.Id,
                    CreatedAt = now,
                    CreatedBy = userId,
                    UpdatedAt = now,
                    UpdatedBy = userId
                });

                assignedPermissions.Add((role.Id, permission.Id));
            }
        }

        await context.SaveChangesAsync();

        logger.LogInformation("Seeded or updated {RoleCount} roles", roles.Count);
        return roles;
    }

    private sealed record RoleSeed(
        string Name,
        string? DepartmentName,
        string Description,
        int HierarchyLevel,
        int Priority,
        bool IsSystemRole,
        string? PermissionKey,
        bool AssignAllPermissions = false);

    private static async Task SeedAdminUserAsync(
        RoomixDbContext context,
        List<Role> roles,
        IPasswordHashingService passwordHashingService,
        Guid tenantId,
        Guid userId,
        ILogger logger)
    {
        logger.LogInformation("Seeding admin user...");

        var adminRole = roles.First(r => r.Name == RoleNames.SystemAdministrator);
        const string adminEmail = "admin@roomixos.com";
        var now = DateTime.UtcNow;

        var adminUser = await context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email == adminEmail);

        if (adminUser == null)
        {
            adminUser = new User
            {
                Id = userId,
                Email = adminEmail,
                CreatedAt = now,
                CreatedBy = userId
            };

            await context.Users.AddAsync(adminUser);
            logger.LogInformation("Added admin user {Email}", adminEmail);
        }
        else if (adminUser.Id != userId)
        {
            userId = adminUser.Id;
        }

        adminUser.FirstName = "System";
        adminUser.LastName = "Administrator";
        adminUser.PhoneNumber = null;
        adminUser.Department = "IT";
        adminUser.HotelId = null;
        adminUser.PasswordHash = passwordHashingService.HashPassword("Admin123!");
        adminUser.PasswordSalt = string.Empty;
        adminUser.IsActive = true;
        adminUser.IsEmailVerified = true;
        adminUser.EmailVerificationToken = null;
        adminUser.EmailVerificationTokenExpiry = null;
        adminUser.PasswordResetToken = null;
        adminUser.PasswordResetTokenExpiry = null;
        adminUser.FailedLoginAttempts = 0;
        adminUser.LockedOutUntil = null;
        adminUser.TenantId = tenantId;
        adminUser.UpdatedAt = now;
        adminUser.UpdatedBy = userId;

        var userRole = await context.UserRoles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(ur => ur.UserId == adminUser.Id && ur.RoleId == adminRole.Id);

        if (userRole == null)
        {
            userRole = new UserRole
            {
                Id = Guid.NewGuid(),
                UserId = adminUser.Id,
                RoleId = adminRole.Id,
                AssignedAt = now,
                AssignedByUserId = null,
                TenantId = tenantId,
                CreatedAt = now,
                CreatedBy = userId,
                UpdatedAt = now,
                UpdatedBy = userId
            };

            await context.UserRoles.AddAsync(userRole);
        }
        else
        {
            userRole.TenantId = tenantId;
            userRole.UpdatedAt = now;
            userRole.UpdatedBy = userId;
        }

        await context.SaveChangesAsync();

        logger.LogInformation("Seeded or updated admin user: {Email}", adminEmail);
    }

    /// <summary>
    /// Gets permissions for a specific role based on role name
    /// This provides a single source of truth for role-permission assignments
    /// </summary>
    private static List<Permission> GetPermissionsForRole(string roleName, List<Permission> allPermissions)
    {
        return roleName switch
        {
            "HotelAdmin" => allPermissions.Where(p =>
                p.Resource == "Hotels" ||
                p.Resource == "Rooms" ||
                p.Resource == "Restaurants" ||
                p.Resource == "Menus" ||
                p.Resource == "MenuCategories" ||
                p.Resource == "MenuItems" ||
                (p.Resource == "Kitchen" && p.Action == "View") ||
                p.Resource == "Staff" ||
                p.Resource == "Dashboard" ||
                p.Resource == "Reports" ||
                p.Resource == "Housekeeping" ||
                p.Resource == "Spa" ||
                (p.Resource == "Users" && (p.Action == "View" || p.Action == "Update" || p.Action == "ManageRoles"))).ToList(),

            "HotelManager" => allPermissions.Where(p =>
                p.Resource == "Hotels" ||
                p.Resource == "Rooms" ||
                p.Resource == "Restaurants" ||
                p.Resource == "Menus" ||
                p.Resource == "MenuCategories" ||
                p.Resource == "MenuItems" ||
                (p.Resource == "Kitchen" && (p.Action == "View" || p.Action == "ManageQueue")) ||
                p.Resource == "Staff" ||
                p.Resource == "Users" ||
                p.Resource == "Roles" ||
                p.Resource == "Dashboard" ||
                p.Resource == "Reports").ToList(),

            "RestaurantManager" => allPermissions.Where(p =>
                p.Resource == "Restaurants" ||
                p.Resource == "Menus" ||
                p.Resource == "MenuCategories" ||
                p.Resource == "MenuItems" ||
                p.Resource == "Kitchen" ||
                (p.Resource == "Users" && (p.Action == "ManageRoles" || p.Action == "Create"))).ToList(),

            "FrontDeskManager" => allPermissions.Where(p =>
                (p.Resource == "Menus" && p.Action == "View") ||
                p.Resource == "Dashboard" ||
                (p.Resource == "Hotels" && p.Action == "View") ||
                (p.Resource == "Rooms") ||
                (p.Resource == "Users" && p.Action == "View")).ToList(),

            "FrontDeskAgent" => allPermissions.Where(p =>
                (p.Resource == "Menus" && p.Action == "View") ||
                p.Resource == "Dashboard" ||
                (p.Resource == "Hotels" && p.Action == "View") ||
                (p.Resource == "Rooms" && (p.Action == "View" || p.Action == "Update" || p.Action == "ChangeStatus")) ||
                (p.Resource == "Users" && p.Action == "View")).ToList(),

            "HousekeepingManager" => allPermissions.Where(p =>
                p.Resource == "Dashboard" ||
                p.Resource == "Staff" ||
                (p.Resource == "Hotels" && p.Action == "View") ||
                p.Resource == "Rooms" ||
                (p.Resource == "Users" && (p.Action == "View" || p.Action == "ManageRoles" || p.Action == "Create"))).ToList(),

            "HousekeepingStaff" => allPermissions.Where(p =>
                p.Resource == "Dashboard" ||
                (p.Resource == "Hotels" && p.Action == "View") ||
                (p.Resource == "Rooms" && (p.Action == "View" || p.Action == "Update" || p.Action == "ChangeStatus"))).ToList(),

            "MaintenanceManager" => allPermissions.Where(p =>
                p.Resource == "Dashboard" ||
                p.Resource == "Staff" ||
                (p.Resource == "Hotels" && p.Action == "View") ||
                p.Resource == "Rooms" ||
                p.Resource == "Maintenance" ||
                (p.Resource == "Users" && (p.Action == "View" || p.Action == "ManageRoles" || p.Action == "Create"))).ToList(),

            "SpaManager" => allPermissions.Where(p =>
                p.Resource == "Spa" ||
                p.Resource == "Dashboard" ||
                p.Resource == "Staff" ||
                (p.Resource == "Hotels" && p.Action == "View") ||
                (p.Resource == "Users" && (p.Action == "View" || p.Action == "ManageRoles" || p.Action == "Create"))).ToList(),

            "GuestExperienceManager" => allPermissions.Where(p =>
                p.Resource == "GuestExperience" ||
                p.Resource == "Dashboard" ||
                p.Resource == "Staff" ||
                (p.Resource == "Hotels" && p.Action == "View") ||
                (p.Resource == "Restaurants" && p.Action == "View") ||
                (p.Resource == "Menus" && p.Action == "View") ||
                (p.Resource == "MenuCategories" && p.Action == "View") ||
                (p.Resource == "MenuItems" && p.Action == "View") ||
                (p.Resource == "Users" && (p.Action == "View" || p.Action == "ManageRoles" || p.Action == "Create"))).ToList(),

            "KitchenStaff" => allPermissions.Where(p =>
                p.Resource == "Kitchen" ||
                (p.Resource == "Menus" && p.Action == "View") ||
                (p.Resource == "MenuItems" && p.Action == "View") ||
                (p.Resource == "Restaurants" && (p.Action == "Kitchen" || p.Action == "Delivery" || p.Action == "Orders")) ||
                p.Resource == "Dashboard").ToList(),

            "MaintenanceStaff" => allPermissions.Where(p =>
                p.Resource == "Dashboard" ||
                (p.Resource == "Hotels" && p.Action == "View") ||
                (p.Resource == "Rooms" && p.Action == "View") ||
                (p.Resource == "Maintenance" && (p.Action == "View" || p.Action == "Accept" || p.Action == "Update" || p.Action == "Complete" || p.Action == "Feedback"))).ToList(),

            "TransportStaff" => allPermissions.Where(p =>
                p.Resource == "Dashboard" ||
                (p.Resource == "Hotels" && p.Action == "View") ||
                (p.Resource == "Transport" && (p.Action == "View" || p.Action == "Accept" || p.Action == "UpdateStatus" || p.Action == "Complete" || p.Action == "Feedback"))).ToList(),

            "Driver" => allPermissions.Where(p =>
                p.Resource == "Dashboard" ||
                (p.Resource == "Hotels" && p.Action == "View") ||
                (p.Resource == "Transport" && (p.Action == "View" || p.Action == "Accept" || p.Action == "UpdateStatus" || p.Action == "Complete" || p.Action == "Feedback"))).ToList(),

            "Transport Manager" => allPermissions.Where(p =>
                p.Resource == "Dashboard" ||
                p.Resource == "Hotels" ||
                p.Resource == "Rooms" ||
                p.Resource == "Transport").ToList(),

            "SpaStaff" => allPermissions.Where(p =>
                p.Resource == "Spa" ||
                p.Resource == "Dashboard" ||
                (p.Resource == "Hotels" && p.Action == "View")).ToList(),

            "GuestExperienceStaff" => allPermissions.Where(p =>
                p.Resource == "GuestExperience" ||
                p.Resource == "Dashboard" ||
                (p.Resource == "Hotels" && p.Action == "View") ||
                (p.Resource == "Menus" && p.Action == "View") ||
                (p.Resource == "MenuItems" && p.Action == "View")).ToList(),

            "LaundryManager" => allPermissions.Where(p =>
                p.Resource == "Dashboard" ||
                p.Resource == "Staff" ||
                (p.Resource == "Hotels" && p.Action == "View") ||
                p.Resource == "Rooms" ||
                p.Resource == "Laundry" ||
                (p.Resource == "Users" && (p.Action == "View" || p.Action == "ManageRoles" || p.Action == "Create"))).ToList(),

            "LaundryStaff" => allPermissions.Where(p =>
                p.Resource == "Dashboard" ||
                (p.Resource == "Hotels" && p.Action == "View") ||
                (p.Resource == "Rooms" && p.Action == "View") ||
                (p.Resource == "Laundry" && (p.Action == "View" || p.Action == "Accept" || p.Action == "Assign" || p.Action == "Update" || p.Action == "UpdateStatus" || p.Action == "Complete" || p.Action == "Feedback"))).ToList(),

            "NewUser" => allPermissions.Where(p =>
                (p.Resource == "Users" && p.Action == "View")).ToList(),

            "Guest" => allPermissions.Where(p =>
                (p.Resource == "Restaurants" && p.Action == "View") ||
                (p.Resource == "Menus" && p.Action == "View") ||
                (p.Resource == "MenuCategories" && p.Action == "View") ||
                (p.Resource == "MenuItems" && p.Action == "View") ||
                (p.Resource == "Order" && (p.Action == "Read" || p.Action == "Create")) ||
                (p.Resource == "GuestExperience" && (p.Action == "View" || p.Action == "Read" || p.Action == "Create")) ||
                (p.Resource == "Housekeeping" && (p.Action == "View" || p.Action == "Create" || p.Action == "Cancel" || p.Action == "Feedback")) ||
                (p.Resource == "Transport" && (p.Action == "View" || p.Action == "Create" || p.Action == "Cancel" || p.Action == "Feedback")) ||
                (p.Resource == "Maintenance" && (p.Action == "View" || p.Action == "Create" || p.Action == "Cancel" || p.Action == "Feedback")) ||
                (p.Resource == "Laundry" && (p.Action == "View" || p.Action == "Create" || p.Action == "Cancel" || p.Action == "Update" || p.Action == "Feedback" || p.Action == "ConfirmDelivery")) ||
                (p.Resource == "SpaAppointments" && (p.Action == "ViewOwn" || p.Action == "Create" || p.Action == "UpdateOwn" || p.Action == "CancelOwn"))).ToList(),

            _ => new List<Permission>()
        };
    }
}
