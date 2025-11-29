using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Domain.Auth.Extensions;

/// <summary>
/// Extension methods for role-related operations and hierarchy management (database-driven)
/// Note: This class provides reference methods for validation, actual business logic should use services
/// </summary>
public static class RoleExtensions
{
    /// <summary>
    /// Hierarchy level constants for reference
    /// </summary>
    public static class HierarchyLevels
    {
        public const int SystemAdministrator = 1000;
        public const int TenantAdmin = 950;
        public const int HotelAdmin = 900;
        public const int HotelManager = 850;
        
        // Department Managers (700-799)
        public const int RestaurantManager = 750;
        public const int HousekeepingManager = 740;
        public const int FrontDeskManager = 730;
        public const int SpaManager = 720;
        public const int MaintenanceManager = 710;
        public const int GuestExperienceManager = 700;
        
        // Department Staff (600-699)
        public const int KitchenStaff = 650;
        public const int HousekeepingStaff = 640;
        public const int FrontDeskAgent = 630;
        public const int SpaStaff = 620;
        public const int MaintenanceStaff = 610;
        public const int TransportStaff = 605;
        public const int GuestExperienceStaff = 600;
    }

    /// <summary>
    /// Gets the hierarchy level for a role name (for reference only)
    /// Note: In production, use IRoleHierarchyService.GetRoleHierarchyLevelByNameAsync()
    /// </summary>
    /// <param name="roleName">The role name</param>
    /// <returns>The hierarchy level, or 0 if not found</returns>
    public static int GetReferenceHierarchyLevel(this string roleName)
    {
        return roleName switch
        {
            RoleNames.SystemAdministrator => HierarchyLevels.SystemAdministrator,
            RoleNames.TenantAdmin => HierarchyLevels.TenantAdmin,
            RoleNames.HotelAdmin => HierarchyLevels.HotelAdmin,
            RoleNames.HotelManager => HierarchyLevels.HotelManager,
            RoleNames.RestaurantManager => HierarchyLevels.RestaurantManager,
            RoleNames.HousekeepingManager => HierarchyLevels.HousekeepingManager,
            RoleNames.FrontDeskManager => HierarchyLevels.FrontDeskManager,
            RoleNames.SpaManager => HierarchyLevels.SpaManager,
            RoleNames.MaintenanceManager => HierarchyLevels.MaintenanceManager,
            RoleNames.GuestExperienceManager => HierarchyLevels.GuestExperienceManager,
            RoleNames.KitchenStaff => HierarchyLevels.KitchenStaff,
            RoleNames.HousekeepingStaff => HierarchyLevels.HousekeepingStaff,
            RoleNames.FrontDeskAgent => HierarchyLevels.FrontDeskAgent,
            RoleNames.SpaStaff => HierarchyLevels.SpaStaff,
            RoleNames.MaintenanceStaff => HierarchyLevels.MaintenanceStaff,
            RoleNames.TransportStaff => HierarchyLevels.TransportStaff,
            RoleNames.GuestExperienceStaff => HierarchyLevels.GuestExperienceStaff,
            _ => 0
        };
    }

    /// <summary>
    /// Gets the reference department name for a role name (for validation only)
    /// Note: In production, use IDepartmentService.GetRoleDepartmentAsync()
    /// </summary>
    /// <param name="roleName">The role name</param>
    /// <returns>The department name, or null if not department-specific</returns>
    public static string? GetReferenceDepartmentName(this string roleName)
    {
        return roleName switch
        {
            // Hotel-level roles (no department)
            RoleNames.SystemAdministrator => null,
            RoleNames.TenantAdmin => null,
            RoleNames.HotelAdmin => null,
            RoleNames.HotelManager => null,
            
            // Food & Beverage Department
            RoleNames.RestaurantManager => DepartmentNames.FoodAndBeverage,
            RoleNames.KitchenStaff => DepartmentNames.Kitchen,
            
            // Housekeeping Department
            RoleNames.HousekeepingManager => DepartmentNames.Housekeeping,
            RoleNames.HousekeepingStaff => DepartmentNames.Housekeeping,
            
            // Front Office Department
            RoleNames.FrontDeskManager => DepartmentNames.FrontOffice,
            RoleNames.FrontDeskAgent => DepartmentNames.FrontOffice,
            
            // Spa Department
            RoleNames.SpaManager => DepartmentNames.SpaWellness,
            RoleNames.SpaStaff => DepartmentNames.SpaWellness,
            
            // Maintenance Department
            RoleNames.MaintenanceManager => DepartmentNames.Maintenance,
            RoleNames.MaintenanceStaff => DepartmentNames.Maintenance,
            
            // Transport Department
            RoleNames.TransportStaff => DepartmentNames.Transport,
            
            // Guest Experience Department
            RoleNames.GuestExperienceManager => DepartmentNames.GuestExperience,
            RoleNames.GuestExperienceStaff => DepartmentNames.GuestExperience,
            
            _ => null
        };
    }

    /// <summary>
    /// Checks if a role name is a system-level role (for reference only)
    /// </summary>
    /// <param name="roleName">The role name</param>
    /// <returns>True if system level, false otherwise</returns>
    public static bool IsSystemLevelRole(this string roleName)
    {
        return roleName.GetReferenceHierarchyLevel() >= 1000;
    }

    /// <summary>
    /// Checks if a role name is a tenant-level role (for reference only)
    /// </summary>
    /// <param name="roleName">The role name</param>
    /// <returns>True if tenant level, false otherwise</returns>
    public static bool IsTenantLevelRole(this string roleName)
    {
        var level = roleName.GetReferenceHierarchyLevel();
        return level >= 900 && level < 1000;
    }

    /// <summary>
    /// Checks if a role name is a hotel-level role (for reference only)
    /// </summary>
    /// <param name="roleName">The role name</param>
    /// <returns>True if hotel level, false otherwise</returns>
    public static bool IsHotelLevelRole(this string roleName)
    {
        var level = roleName.GetReferenceHierarchyLevel();
        return level >= 800 && level < 900;
    }

    /// <summary>
    /// Checks if a role name is a department manager role (for reference only)
    /// </summary>
    /// <param name="roleName">The role name</param>
    /// <returns>True if department manager, false otherwise</returns>
    public static bool IsDepartmentManagerRole(this string roleName)
    {
        var level = roleName.GetReferenceHierarchyLevel();
        return level >= 700 && level < 800;
    }

    /// <summary>
    /// Checks if a role name is a department staff role (for reference only)
    /// </summary>
    /// <param name="roleName">The role name</param>
    /// <returns>True if department staff, false otherwise</returns>
    public static bool IsDepartmentStaffRole(this string roleName)
    {
        var level = roleName.GetReferenceHierarchyLevel();
        return level >= 600 && level < 700;
    }

    /// <summary>
    /// Checks if two role names belong to the same department (for reference only)
    /// Note: In production, use IDepartmentService.AreRolesInSameDepartmentAsync()
    /// </summary>
    /// <param name="roleName1">First role name</param>
    /// <param name="roleName2">Second role name</param>
    /// <returns>True if same department, false otherwise</returns>
    public static bool BelongsToSameDepartment(this string roleName1, string roleName2)
    {
        var dept1 = roleName1.GetReferenceDepartmentName();
        var dept2 = roleName2.GetReferenceDepartmentName();
        return dept1 != null && dept2 != null && dept1.Equals(dept2, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Checks if a role name is a critical role (system or management level)
    /// </summary>
    /// <param name="roleName">The role name</param>
    /// <returns>True if critical role, false otherwise</returns>
    public static bool IsCriticalRole(this string roleName)
    {
        return RoleNames.CriticalRoles.Contains(roleName, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Gets the priority level of a role (for reference only)
    /// </summary>
    /// <param name="roleName">The role name</param>
    /// <returns>The priority level or "Unknown" if not found</returns>
    public static string GetRolePriority(this string roleName)
    {
        if (RoleNames.CriticalRoles.Contains(roleName)) return "Critical";
        if (RoleNames.HighPriorityRoles.Contains(roleName)) return "High";
        if (RoleNames.StaffRoles.Contains(roleName)) return "Staff";
        return "Unknown";
    }
}