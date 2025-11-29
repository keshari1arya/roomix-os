using FluentValidation;

namespace RoomixOS.Application.Maintenance.Requests;

/// <summary>
/// Request DTO for assigning staff to a maintenance request
/// </summary>
public class AssignMaintenanceStaffRequest
{
    /// <summary>
    /// User ID of the maintenance staff member to assign
    /// </summary>
    public Guid StaffUserId { get; set; }
}

/// <summary>
/// Validator for AssignMaintenanceStaffRequest
/// </summary>
public class AssignMaintenanceStaffRequestValidator : AbstractValidator<AssignMaintenanceStaffRequest>
{
    public AssignMaintenanceStaffRequestValidator()
    {
        RuleFor(x => x.StaffUserId)
            .NotEmpty()
            .WithMessage("Staff user ID is required");
    }
}

