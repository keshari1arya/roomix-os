namespace RoomixOS.Domain.Maintenance.Enums;

/// <summary>
/// Represents the type of maintenance request
/// </summary>
public enum MaintenanceRequestType
{
    /// <summary>
    /// Equipment malfunction or breakdown
    /// </summary>
    EquipmentMalfunction = 1,

    /// <summary>
    /// Preventive maintenance scheduled task
    /// </summary>
    PreventiveMaintenance = 2,

    /// <summary>
    /// Safety issue requiring immediate attention
    /// </summary>
    SafetyIssue = 3,

    /// <summary>
    /// Room temperature control adjustment
    /// </summary>
    TemperatureControl = 4,

    /// <summary>
    /// Room lighting control adjustment
    /// </summary>
    LightingControl = 5,

    /// <summary>
    /// General repair or maintenance
    /// </summary>
    GeneralRepair = 6,

    /// <summary>
    /// Other maintenance requests
    /// </summary>
    Other = 7
}

