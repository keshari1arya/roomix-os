namespace RoomixOS.Domain.Auth.Constants;

/// <summary>
/// Constants for all role names in the RoomixOS system
/// Provides a single source of truth for role names across the application
/// </summary>
public static class RoleNames
{
    // Critical Roles (System & Management)
    /// <summary>
    /// System administrator with full access to all features
    /// </summary>
    public const string SystemAdministrator = "System Administrator";

    /// <summary>
    /// Tenant administrator for hotel chain group management
    /// </summary>
    public const string TenantAdmin = "Tenant Admin";

    /// <summary>
    /// Hotel administrator for individual hotel management
    /// </summary>
    public const string HotelAdmin = "Hotel Admin";

    /// <summary>
    /// Hotel manager for operational management within hotel
    /// </summary>
    public const string HotelManager = "Hotel Manager";

    /// <summary>
    /// Front desk manager responsible for guest check-in/out and reservations
    /// </summary>
    public const string FrontDeskManager = "Front Desk Manager";

    /// <summary>
    /// Housekeeping manager responsible for room cleaning coordination
    /// </summary>
    public const string HousekeepingManager = "Housekeeping Manager";

    /// <summary>
    /// Restaurant manager responsible for food and beverage operations
    /// </summary>
    public const string RestaurantManager = "Restaurant Manager";

    /// <summary>
    /// Transport manager responsible for transport operations and driver coordination
    /// </summary>
    public const string TransportManager = "Transport Manager";

    /// <summary>
    /// Laundry manager responsible for laundry operations and staff coordination
    /// </summary>
    public const string LaundryManager = "Laundry Manager";

    // High Priority Roles (Operations)
    /// <summary>
    /// Front desk agent handling guest check-in/out and basic reservations
    /// </summary>
    public const string FrontDeskAgent = "Front Desk Agent";

    /// <summary>
    /// Housekeeping staff responsible for room cleaning and amenity restocking
    /// </summary>
    public const string HousekeepingStaff = "Housekeeping Staff";

    /// <summary>
    /// Kitchen staff responsible for food preparation and order fulfillment
    /// </summary>
    public const string KitchenStaff = "Kitchen Staff";

    /// <summary>
    /// Maintenance manager responsible for facility repairs and safety protocols
    /// </summary>
    public const string MaintenanceManager = "Maintenance Manager";

    /// <summary>
    /// Guest experience manager responsible for guest experience and service coordination
    /// </summary>
    public const string GuestExperienceManager = "Guest Experience Manager";

    // Medium Priority Roles (Specialized)
    /// <summary>
    /// Spa manager responsible for spa operations and treatment coordination
    /// </summary>
    public const string SpaManager = "Spa Manager";

    /// <summary>
    /// Spa coordinator/reception handling bookings and day-to-day scheduling
    /// </summary>
    public const string SpaCoordinatorReception = "Spa Coordinator/Reception";

    /// <summary>
    /// Spa therapist providing treatments to guests
    /// </summary>
    public const string SpaTherapist = "Spa Therapist";

    /// <summary>
    /// Driver responsible for guest transportation services
    /// </summary>
    public const string Driver = "Driver";

    /// <summary>
    /// Transport staff responsible for guest transportation services (Legacy)
    /// </summary>
    public const string TransportStaff = "Transport Staff";

    /// <summary>
    /// Maintenance staff responsible for facility maintenance and repairs
    /// </summary>
    public const string MaintenanceStaff = "Maintenance Staff";

    /// <summary>
    /// Spa staff responsible for spa treatments and guest services
    /// </summary>
    public const string SpaStaff = "Spa Staff";

    /// <summary>
    /// Guest experience staff responsible for guest services and coordination
    /// </summary>
    public const string GuestExperienceStaff = "Guest Experience Staff";

    /// <summary>
    /// Laundry staff responsible for laundry processing and delivery
    /// </summary>
    public const string LaundryStaff = "Laundry Staff";

    // Legacy/Generic Roles

    /// <summary>
    /// Default role for new users (fallback)
    /// </summary>
    public const string User = "User";

    /// <summary>
    /// Role assigned to newly registered users
    /// </summary>
    public const string NewUser = "New User";

    /// <summary>
    /// Role assigned to guests
    /// </summary>
    public const string Guest = "Guest";

    /// <summary>
    /// Gets all critical roles (System and Management level)
    /// </summary>
    public static readonly string[] CriticalRoles = new[]
    {
        SystemAdministrator,
        TenantAdmin,
        HotelAdmin,
        HotelManager,
        FrontDeskManager,
        HousekeepingManager,
        RestaurantManager,
        TransportManager,
        LaundryManager
    };

    /// <summary>
    /// Gets all tenant-level roles (can access all hotels in tenant)
    /// </summary>
    public static readonly string[] TenantLevelRoles =
    [
        SystemAdministrator,
        TenantAdmin
    ];

    /// <summary>
    /// Gets all high priority roles (Operations level)
    /// </summary>
    public static readonly string[] HighPriorityRoles = new[]
    {
        FrontDeskAgent,
        HousekeepingStaff,
        KitchenStaff,
        MaintenanceManager,
        GuestExperienceManager,
        LaundryManager
    };

    /// <summary>
    /// Gets all staff level roles (600-699 hierarchy level)
    /// </summary>
    public static readonly string[] StaffRoles = new[]
    {
        GuestExperienceStaff,
        Driver,
        TransportStaff,
        MaintenanceStaff,
        SpaStaff,
        SpaTherapist,
        SpaCoordinatorReception,
        FrontDeskAgent,
        HousekeepingStaff,
        KitchenStaff,
        LaundryStaff
    };

    /// <summary>
    /// Gets all department manager roles (700-799 hierarchy level)
    /// </summary>
    public static readonly string[] DepartmentManagerRoles = new[]
    {
        GuestExperienceManager,
        MaintenanceManager,
        SpaManager,
        FrontDeskManager,
        HousekeepingManager,
        RestaurantManager,
        TransportManager,
        LaundryManager
    };

    /// <summary>
    /// Gets all medium priority roles (Specialized level)
    /// </summary>
    public static readonly string[] MediumPriorityRoles = new[]
    {
        SpaManager
    };

    /// <summary>
    /// Gets all essential roles (Critical + Department Managers + High Priority + Staff)
    /// </summary>
    public static readonly string[] EssentialRoles = CriticalRoles
        .Concat(DepartmentManagerRoles)
        .Concat(HighPriorityRoles)
        .Concat(StaffRoles)
        .Distinct()
        .ToArray();

    /// <summary>
    /// Gets all roles including legacy roles
    /// </summary>
    public static readonly string[] AllRoles = EssentialRoles
        .Concat(new[] { User, NewUser })
        .ToArray();

    /// <summary>
    /// Gets roles by priority level
    /// </summary>
    public static readonly Dictionary<string, string[]> RolesByPriority = new()
    {
        { "Critical", CriticalRoles },
        { "DepartmentManagers", DepartmentManagerRoles },
        { "High", HighPriorityRoles },
        { "Staff", StaffRoles },
        { "Medium", MediumPriorityRoles }
    };

    /// <summary>
    /// Checks if a role name is a critical role
    /// </summary>
    /// <param name="roleName">The role name to check</param>
    /// <returns>True if the role is critical, false otherwise</returns>
    public static bool IsCriticalRole(string roleName)
    {
        return CriticalRoles.Contains(roleName);
    }

    /// <summary>
    /// Checks if a role name is a high priority role
    /// </summary>
    /// <param name="roleName">The role name to check</param>
    /// <returns>True if the role is high priority, false otherwise</returns>
    public static bool IsHighPriorityRole(string roleName)
    {
        return HighPriorityRoles.Contains(roleName);
    }

    /// <summary>
    /// Checks if a role name is a medium priority role
    /// </summary>
    /// <param name="roleName">The role name to check</param>
    /// <returns>True if the role is medium priority, false otherwise</returns>
    public static bool IsMediumPriorityRole(string roleName)
    {
        return MediumPriorityRoles.Contains(roleName);
    }

    /// <summary>
    /// Checks if a role name is a department manager role
    /// </summary>
    /// <param name="roleName">The role name to check</param>
    /// <returns>True if the role is a department manager, false otherwise</returns>
    public static bool IsDepartmentManagerRole(string roleName)
    {
        return DepartmentManagerRoles.Contains(roleName);
    }

    /// <summary>
    /// Checks if a role name is a staff level role
    /// </summary>
    /// <param name="roleName">The role name to check</param>
    /// <returns>True if the role is staff level, false otherwise</returns>
    public static bool IsStaffRole(string roleName)
    {
        return StaffRoles.Contains(roleName);
    }

    /// <summary>
    /// Checks if a role name is an essential role
    /// </summary>
    /// <param name="roleName">The role name to check</param>
    /// <returns>True if the role is essential, false otherwise</returns>
    public static bool IsEssentialRole(string roleName)
    {
        return EssentialRoles.Contains(roleName);
    }

    /// <summary>
    /// Gets the priority level of a role
    /// </summary>
    /// <param name="roleName">The role name to check</param>
    /// <returns>The priority level or null if not found</returns>
    public static string? GetRolePriority(string roleName)
    {
        if (IsCriticalRole(roleName)) return "Critical";
        if (IsDepartmentManagerRole(roleName)) return "DepartmentManagers";
        if (IsHighPriorityRole(roleName)) return "High";
        if (IsStaffRole(roleName)) return "Staff";
        if (IsMediumPriorityRole(roleName)) return "Medium";
        return null;
    }
}
