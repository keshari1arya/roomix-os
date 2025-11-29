using FluentValidation;

namespace RoomixOS.Application.Hotels.Request;

/// <summary>
/// Request to set room maintenance status
/// </summary>
public class SetMaintenanceRequest
{
    /// <summary>
    /// Whether the room requires maintenance attention
    /// </summary>
    public bool RequiresMaintenance { get; set; }

    /// <summary>
    /// Optional maintenance notes
    /// </summary>
    public string? Notes { get; set; }
}

/// <summary>
/// Validator for SetMaintenanceRequest
/// </summary>
public class SetMaintenanceRequestValidator : AbstractValidator<SetMaintenanceRequest>
{
    public SetMaintenanceRequestValidator()
    {
        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.Notes))
            .WithMessage("Maintenance notes cannot exceed 500 characters");
    }
}

