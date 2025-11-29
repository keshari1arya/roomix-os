using FluentValidation;

namespace RoomixOS.Application.Laundry.Request;

/// <summary>
/// Request to assign staff to a laundry request
/// </summary>
public sealed class AssignLaundryStaffRequest
{
    public Guid StaffUserId { get; set; }
}

/// <summary>
/// Validator for AssignLaundryStaffRequest
/// </summary>
public sealed class AssignLaundryStaffRequestValidator : AbstractValidator<AssignLaundryStaffRequest>
{
    public AssignLaundryStaffRequestValidator()
    {
        RuleFor(x => x.StaffUserId)
            .NotEmpty()
            .WithMessage("Staff user ID is required");
    }
}

