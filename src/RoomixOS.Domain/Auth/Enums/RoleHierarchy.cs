namespace RoomixOS.Domain.Auth.Enums;

/// <summary>
/// Enumeration defining the hierarchy levels for different roles in the system
/// Higher numeric values indicate higher authority levels
/// </summary>
public enum RoleHierarchy
{
    // Staff Level (600-699)
    GuestExperienceStaff = 600,
    TransportStaff = 605,
    MaintenanceStaff = 610,
    SpaStaff = 620,
    FrontDeskAgent = 630,
    HousekeepingStaff = 640,
    KitchenStaff = 650,

    // Department Managers (700-799)
    GuestExperienceManager = 700,
    MaintenanceManager = 710,
    SpaManager = 720,
    FrontDeskManager = 730,
    HousekeepingManager = 740,
    RestaurantManager = 750,

    // Hotel Level (800-899)
    HotelManager = 800,
    HotelAdmin = 850,

    // Tenant Level (900-999)
    TenantAdmin = 900,

    // System Level (1000+)
    SystemAdministrator = 1000
}