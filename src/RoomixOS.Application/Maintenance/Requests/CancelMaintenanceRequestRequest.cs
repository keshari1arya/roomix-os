using FluentValidation;

namespace RoomixOS.Application.Maintenance.Requests;

/// <summary>
/// Request DTO for cancelling a maintenance request
/// </summary>
public class CancelMaintenanceRequestRequest
{
    /// <summary>
    /// Reason for cancellation
    /// </summary>
    public string Reason { get; set; } = string.Empty;
}

/// <summary>
/// Validator for CancelMaintenanceRequestRequest
/// </summary>
public class CancelMaintenanceRequestRequestValidator : AbstractValidator<CancelMaintenanceRequestRequest>
{
    public CancelMaintenanceRequestRequestValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty()
            .WithMessage("Cancellation reason is required")
            .MaximumLength(500)
            .WithMessage("Cancellation reason cannot exceed 500 characters");
    }
}

