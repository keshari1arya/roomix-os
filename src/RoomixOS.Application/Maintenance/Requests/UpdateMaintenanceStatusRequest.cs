using FluentValidation;
using RoomixOS.Domain.Maintenance.Enums;

namespace RoomixOS.Application.Maintenance.Requests;

/// <summary>
/// Request DTO for updating maintenance request status
/// </summary>
public class UpdateMaintenanceStatusRequest
{
    /// <summary>
    /// New status for the maintenance request
    /// </summary>
    public MaintenanceStatus NewStatus { get; set; }

    /// <summary>
    /// Optional notes about the status change
    /// </summary>
    public string? Notes { get; set; }
}

/// <summary>
/// Validator for UpdateMaintenanceStatusRequest
/// </summary>
public class UpdateMaintenanceStatusRequestValidator : AbstractValidator<UpdateMaintenanceStatusRequest>
{
    public UpdateMaintenanceStatusRequestValidator()
    {
        RuleFor(x => x.NewStatus)
            .IsInEnum()
            .WithMessage("Invalid status provided");

        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.Notes))
            .WithMessage("Notes cannot exceed 500 characters");
    }
}

