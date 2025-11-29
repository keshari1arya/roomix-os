using Microsoft.EntityFrameworkCore;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Tenant.Entities;
using RoomixOS.Domain.Tenant.Enums;
using RoomixOS.Domain.Tenant.Subscription.Entities;
using RoomixOS.Domain.Tenant.Subscription.Enums;
using RoomixOS.Infrastructure.Data.Contexts;

namespace RoomixOS.IntegrationTests.Helpers;

/// <summary>
/// Seeds test database with required roles and permissions
/// </summary>
public static class TestDatabaseSeeder
{
    /// <summary>
    /// Seeds the database with essential roles and permissions for testing
    /// </summary>
    public static async Task SeedEssentialDataAsync(RoomixDbContext context, Guid tenantId)
    {
        // Seed tenant data first
        await SeedTenantDataAsync(context, tenantId);

        // Check which permissions already exist to avoid duplicates
        var existingPermissions = await context.Permissions
            .Select(p => new { p.Resource, p.Action })
            .ToListAsync();
        
        var existingPermissionKeys = existingPermissions
            .Select(p => $"{p.Resource}_{p.Action}")
            .ToHashSet();

        // Create permissions (only if they don't exist)
        var permissions = new List<Permission>
        {
            // User permissions
            new() { Id = Guid.NewGuid(), Name = "User.Read", Action = "Read", Resource = "User", Description = "Read user information", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "User.Write", Action = "Write", Resource = "User", Description = "Write user information", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "User.Delete", Action = "Delete", Resource = "User", Description = "Delete user", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Users.Create", Action = "Create", Resource = "Users", Description = "Create new users", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Users.Read", Action = "Read", Resource = "Users", Description = "Read users", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Users.View", Action = "View", Resource = "Users", Description = "View users", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Users.Update", Action = "Update", Resource = "Users", Description = "Update users", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Users.Delete", Action = "Delete", Resource = "Users", Description = "Delete users", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            
            // Auth permissions
            new() { Id = Guid.NewGuid(), Name = "Auth.Login", Action = "Login", Resource = "Auth", Description = "Login to system", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Auth.Register", Action = "Register", Resource = "Auth", Description = "Register new user", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Auth.ChangePassword", Action = "ChangePassword", Resource = "Auth", Description = "Change password", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Auth.Logout", Action = "Logout", Resource = "Auth", Description = "Logout from system", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Auth.RefreshToken", Action = "RefreshToken", Resource = "Auth", Description = "Refresh access token", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            
            // Role permissions
            new() { Id = Guid.NewGuid(), Name = "Roles.View", Action = "View", Resource = "Roles", Description = "View roles and role information", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Roles.Create", Action = "Create", Resource = "Roles", Description = "Create new roles", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Roles.Update", Action = "Update", Resource = "Roles", Description = "Edit role information", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Roles.Delete", Action = "Delete", Resource = "Roles", Description = "Delete roles", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            
            // Hotel permissions
            new() { Id = Guid.NewGuid(), Name = "Hotels.View", Action = "View", Resource = "Hotels", Description = "View hotel information", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Hotels.Create", Action = "Create", Resource = "Hotels", Description = "Add new hotels", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Hotels.Update", Action = "Update", Resource = "Hotels", Description = "Edit hotel information", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = "Hotels.Delete", Action = "Delete", Resource = "Hotels", Description = "Remove hotels", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            
                // Menu permissions
                new() { Id = Guid.NewGuid(), Name = "Menus.View", Action = "View", Resource = "Menus", Description = "View menu information", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
                new() { Id = Guid.NewGuid(), Name = "Menus.Create", Action = "Create", Resource = "Menus", Description = "Create new menus", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
                new() { Id = Guid.NewGuid(), Name = "Menus.Update", Action = "Update", Resource = "Menus", Description = "Edit menu information", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
                new() { Id = Guid.NewGuid(), Name = "Menus.Delete", Action = "Delete", Resource = "Menus", Description = "Remove menus", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
                
                // Restaurant permissions
                new() { Id = Guid.NewGuid(), Name = "Restaurants.View", Action = "View", Resource = "Restaurants", Description = "View restaurant information", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
                new() { Id = Guid.NewGuid(), Name = "Restaurants.Create", Action = "Create", Resource = "Restaurants", Description = "Create new restaurants", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
                new() { Id = Guid.NewGuid(), Name = "Restaurants.Update", Action = "Update", Resource = "Restaurants", Description = "Edit restaurant information", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
                new() { Id = Guid.NewGuid(), Name = "Restaurants.Delete", Action = "Delete", Resource = "Restaurants", Description = "Remove restaurants", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
                new() { Id = Guid.NewGuid(), Name = "Restaurants.Orders", Action = "Orders", Resource = "Restaurants", Description = "Manage restaurant orders", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
                new() { Id = Guid.NewGuid(), Name = "Restaurants.Kitchen", Action = "Kitchen", Resource = "Restaurants", Description = "Access kitchen operations", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
                
                // User role management permissions
                new() { Id = Guid.NewGuid(), Name = "Users.ManageRoles", Action = "ManageRoles", Resource = "Users", Description = "Manage user roles", CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty }
        };

        // Filter out permissions that already exist
        var newPermissions = permissions
            .Where(p => !existingPermissionKeys.Contains($"{p.Resource}_{p.Action}"))
            .ToList();

        // Check which roles already exist
        var existingRoleNames = await context.Roles
            .Select(r => r.Name)
            .ToListAsync();
        var existingRoleNamesSet = existingRoleNames.ToHashSet();

        // Create roles (only if they don't exist)
        var roles = new List<Role>
        {
            new() { Id = Guid.NewGuid(), Name = RoleNames.SystemAdministrator, Description = "System Administrator", IsSystemRole = true, IsActive = true, HierarchyLevel = 1, Priority = 1, CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = RoleNames.TenantAdmin, Description = "Tenant Administrator", IsSystemRole = true, IsActive = true, HierarchyLevel = 2, Priority = 2, CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = RoleNames.HotelAdmin, Description = "Hotel Administrator", IsSystemRole = true, IsActive = true, HierarchyLevel = 3, Priority = 3, CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = RoleNames.NewUser, Description = "New User", IsSystemRole = true, IsActive = true, HierarchyLevel = 10, Priority = 10, CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty },
            new() { Id = Guid.NewGuid(), Name = RoleNames.Guest, Description = "Guest", IsSystemRole = true, IsActive = true, HierarchyLevel = 11, Priority = 11, CreatedAt = DateTime.UtcNow, CreatedBy = Guid.Empty }
        };

        // Filter out roles that already exist
        var newRoles = roles
            .Where(r => !existingRoleNamesSet.Contains(r.Name))
            .ToList();

        // Get existing roles for role permission mapping
        var allRoles = await context.Roles.ToListAsync();
        var systemAdminRole = allRoles.FirstOrDefault(r => r.Name == RoleNames.SystemAdministrator) 
            ?? newRoles.FirstOrDefault(r => r.Name == RoleNames.SystemAdministrator);
        var newUserRole = allRoles.FirstOrDefault(r => r.Name == RoleNames.NewUser) 
            ?? newRoles.FirstOrDefault(r => r.Name == RoleNames.NewUser);
        var hotelAdminRole = allRoles.FirstOrDefault(r => r.Name == RoleNames.HotelAdmin) 
            ?? newRoles.FirstOrDefault(r => r.Name == RoleNames.HotelAdmin);
        var guestRole = allRoles.FirstOrDefault(r => r.Name == RoleNames.Guest) 
            ?? newRoles.FirstOrDefault(r => r.Name == RoleNames.Guest);

        // Get all permissions (existing + new) for role permission mapping
        var allPermissions = await context.Permissions.ToListAsync();
        var permissionsToUse = allPermissions.Concat(newPermissions).ToList();

        // Create role permissions (only for new combinations)
        var existingRolePermissions = await context.RolePermissions
            .Select(rp => new { rp.RoleId, rp.PermissionId })
            .ToListAsync();
        var existingRolePermissionKeys = existingRolePermissions
            .Select(rp => $"{rp.RoleId}_{rp.PermissionId}")
            .ToHashSet();

        var rolePermissions = new List<RolePermission>();

        // System Administrator gets all permissions
        if (systemAdminRole != null)
        {
            foreach (var permission in permissionsToUse)
            {
                var key = $"{systemAdminRole.Id}_{permission.Id}";
                if (!existingRolePermissionKeys.Contains(key))
                {
                    rolePermissions.Add(new RolePermission
                    {
                        Id = Guid.NewGuid(),
                        RoleId = systemAdminRole.Id,
                        PermissionId = permission.Id,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = Guid.Empty
                    });
                }
            }
        }

        // New User gets all permissions for testing purposes
        if (newUserRole != null)
        {
            foreach (var permission in permissionsToUse)
            {
                var key = $"{newUserRole.Id}_{permission.Id}";
                if (!existingRolePermissionKeys.Contains(key))
                {
                    rolePermissions.Add(new RolePermission
                    {
                        Id = Guid.NewGuid(),
                        RoleId = newUserRole.Id,
                        PermissionId = permission.Id,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = Guid.Empty
                    });
                }
            }
        }

        // Hotel Admin gets all permissions for testing purposes
        if (hotelAdminRole != null)
        {
            foreach (var permission in permissionsToUse)
            {
                var key = $"{hotelAdminRole.Id}_{permission.Id}";
                if (!existingRolePermissionKeys.Contains(key))
                {
                    rolePermissions.Add(new RolePermission
                    {
                        Id = Guid.NewGuid(),
                        RoleId = hotelAdminRole.Id,
                        PermissionId = permission.Id,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = Guid.Empty
                    });
                }
            }
        }

        // Guest gets minimal permissions
        if (guestRole != null)
        {
            var guestPermissions = permissionsToUse.Where(p => p.Name.Contains("Auth.Login") || p.Name.Contains("Auth.Register")).ToList();
            foreach (var permission in guestPermissions)
            {
                var key = $"{guestRole.Id}_{permission.Id}";
                if (!existingRolePermissionKeys.Contains(key))
                {
                    rolePermissions.Add(new RolePermission
                    {
                        Id = Guid.NewGuid(),
                        RoleId = guestRole.Id,
                        PermissionId = permission.Id,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = Guid.Empty
                    });
                }
            }
        }

        // Add only new entities to context
        if (newPermissions.Any())
        {
            context.Permissions.AddRange(newPermissions);
        }
        if (newRoles.Any())
        {
            context.Roles.AddRange(newRoles);
        }
        if (rolePermissions.Any())
        {
            context.RolePermissions.AddRange(rolePermissions);
        }

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Seeds tenant data for testing
    /// </summary>
    private static async Task SeedTenantDataAsync(RoomixDbContext context, Guid tenantId)
    {
        // Check if tenant already exists
        if (await context.Tenants.AnyAsync(t => t.Id == tenantId))
        {
            return; // Tenant already exists
        }

        var tenant = new Tenant
        {
            Id = tenantId,
            Name = "Test Hotel Group",
            Domain = "test-hotel-group",
            LegalName = "Test Hotel Group LLC",
            BusinessNumber = "123456789",
            ContactEmail = "contact@testhotelgroup.com",
            ContactPhone = "+1234567890",
            HeadquartersAddress = "123 Test Street",
            HeadquartersCity = "Test City",
            HeadquartersState = "Test State",
            HeadquartersCountry = "US",
            HeadquartersPostalCode = "12345",
            Website = "https://testhotelgroup.com",
            IndustryType = "Hotel Chain",
            PropertyCount = 0,
            BrandLogoUrl = "",
            BrandColorPrimary = "#007bff",
            BrandColorSecondary = "#6c757d",
            Status = TenantStatus.Active,
            IsActive = true,
            ActivatedAt = DateTime.UtcNow,
            TrialEndsAt = DateTime.UtcNow.AddDays(30),
            OnboardingProgress = 100,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty
        };

        context.Tenants.Add(tenant);

        // Check if a subscription package with Professional tier already exists
        var existingPackage = await context.SubscriptionPackages
            .FirstOrDefaultAsync(p => p.Tier == PackageTier.Professional);

        Guid packageId;
        if (existingPackage != null)
        {
            packageId = existingPackage.Id;
            
            // Check if RestaurantServices feature already exists for this package
            var existingFeature = await context.PackageFeatures
                .FirstOrDefaultAsync(pf => pf.PackageId == packageId && 
                                           pf.FeatureType == FeatureType.RestaurantServices);
            
            if (existingFeature == null)
            {
                // Create feature only if it doesn't exist
                var packageFeature = new PackageFeature
                {
                    Id = Guid.NewGuid(),
                    PackageId = packageId,
                    FeatureType = FeatureType.RestaurantServices,
                    IsEnabled = true,
                    Configuration = null,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = Guid.Empty
                };
                context.PackageFeatures.Add(packageFeature);
            }
        }
        else
        {
            // Create a new test subscription package with RestaurantServices feature
            packageId = Guid.NewGuid();
            var subscriptionPackage = new SubscriptionPackage
            {
                Id = packageId,
                Name = "Test Package",
                Tier = PackageTier.Professional,
                MonthlyPrice = 99.00m,
                Description = "Test package for integration tests",
                IsActive = true,
                IsDefault = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };

            context.SubscriptionPackages.Add(subscriptionPackage);

            // Add RestaurantServices feature to the package
            var packageFeature = new PackageFeature
            {
                Id = Guid.NewGuid(),
                PackageId = packageId,
                FeatureType = FeatureType.RestaurantServices,
                IsEnabled = true,
                Configuration = null,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };

            context.PackageFeatures.Add(packageFeature);
        }

        // Create tenant subscription
        var tenantSubscription = new TenantSubscription
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            PackageId = packageId,
            Status = SubscriptionStatus.Active,
            StartDate = DateTime.UtcNow,
            EndDate = null,
            TrialEndDate = DateTime.UtcNow.AddDays(30),
            NextBillingDate = DateTime.UtcNow.AddMonths(1),
            LastPaymentDate = DateTime.UtcNow,
            MonthlyAmount = 99.00m,
            IsAutoRenewEnabled = true,
            PaymentMethodId = "test_payment_method",
            CancellationReason = null,
            CancellationDate = null,
            PackageTier = PackageTier.Professional,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Guid.Empty
        };

        context.TenantSubscriptions.Add(tenantSubscription);

        await context.SaveChangesAsync();
    }
}
