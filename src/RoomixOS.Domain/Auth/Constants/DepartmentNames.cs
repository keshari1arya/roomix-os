namespace RoomixOS.Domain.Auth.Constants;

/// <summary>
/// Constants for standard department names in the RoomixOS system
/// Provides a single source of truth for department names for reference and validation
/// Note: These are reference constants - actual departments are stored in database
/// </summary>
public static class DepartmentNames
{
    /// <summary>
    /// Front Office department - handles guest check-in/out, reservations, and front desk operations
    /// </summary>
    public const string FrontOffice = "Front Office";

    /// <summary>
    /// Housekeeping department - handles room cleaning, maintenance, and amenity restocking
    /// </summary>
    public const string Housekeeping = "Housekeeping";

    /// <summary>
    /// Food and Beverage department - handles restaurant, kitchen, and dining operations
    /// </summary>
    public const string FoodAndBeverage = "Food and Beverage";

    /// <summary>
    /// Kitchen department - handles food preparation and order fulfillment
    /// </summary>
    public const string Kitchen = "Kitchen";

    /// <summary>
    /// Maintenance department - handles facility repairs, safety protocols, and equipment maintenance
    /// </summary>
    public const string Maintenance = "Maintenance";

    /// <summary>
    /// Guest Experience department - handles guest services, concierge, and experience coordination
    /// </summary>
    public const string GuestExperience = "Guest Experience";

    /// <summary>
    /// Spa and Wellness department - handles spa treatments, wellness programs, and spa services
    /// </summary>
    public const string SpaWellness = "Spa and Wellness";

    /// <summary>
    /// Transportation department - handles guest transportation services
    /// </summary>
    public const string Transport = "Transport";

    /// <summary>
    /// Security department - handles hotel security, surveillance, and safety protocols
    /// </summary>
    public const string Security = "Security";

    /// <summary>
    /// Human Resources department - handles staff management, payroll, and HR operations
    /// </summary>
    public const string HumanResources = "Human Resources";

    /// <summary>
    /// Finance department - handles accounting, billing, and financial operations
    /// </summary>
    public const string Finance = "Finance";

    /// <summary>
    /// Gets all standard department names
    /// </summary>
    public static readonly string[] AllDepartments = new[]
    {
        FrontOffice,
        Housekeeping,
        FoodAndBeverage,
        Kitchen,
        Maintenance,
        GuestExperience,
        SpaWellness,
        Transport,
        Security,
        HumanResources,
        Finance
    };

    /// <summary>
    /// Gets operational departments (core hotel operations)
    /// </summary>
    public static readonly string[] OperationalDepartments = new[]
    {
        FrontOffice,
        Housekeeping,
        FoodAndBeverage,
        Kitchen,
        Maintenance,
        GuestExperience,
        SpaWellness,
        Transport
    };

    /// <summary>
    /// Gets administrative departments (support functions)
    /// </summary>
    public static readonly string[] AdministrativeDepartments = new[]
    {
        Security,
        HumanResources,
        Finance
    };

    /// <summary>
    /// Checks if a department name is a standard department
    /// </summary>
    /// <param name="departmentName">Department name to check</param>
    /// <returns>True if it's a standard department, false otherwise</returns>
    public static bool IsStandardDepartment(string departmentName)
    {
        return AllDepartments.Contains(departmentName, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Checks if a department is operational
    /// </summary>
    /// <param name="departmentName">Department name to check</param>
    /// <returns>True if it's an operational department, false otherwise</returns>
    public static bool IsOperationalDepartment(string departmentName)
    {
        return OperationalDepartments.Contains(departmentName, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Checks if a department is administrative
    /// </summary>
    /// <param name="departmentName">Department name to check</param>
    /// <returns>True if it's an administrative department, false otherwise</returns>
    public static bool IsAdministrativeDepartment(string departmentName)
    {
        return AdministrativeDepartments.Contains(departmentName, StringComparer.OrdinalIgnoreCase);
    }
}