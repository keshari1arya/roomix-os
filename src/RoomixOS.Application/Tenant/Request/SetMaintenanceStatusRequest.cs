using FluentValidation;

namespace RoomixOS.Application.Tenant.Request;

/// <summary>
/// Request to set room maintenance status
/// </summary>
public sealed record SetMaintenanceStatusRequest
{
    /// <summary>
    /// Whether room requires maintenance
    /// </summary>
    public bool RequiresMaintenance { get; init; }

    /// <summary>
    /// Optional maintenance notes
    /// </summary>
    public string? Notes { get; init; }
}

/// <summary>
/// Validator for SetMaintenanceStatusRequest
/// </summary>
public sealed class SetMaintenanceStatusRequestValidator : AbstractValidator<SetMaintenanceStatusRequest>
{
    public SetMaintenanceStatusRequestValidator()
    {
        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.Notes))
            .WithMessage("Maintenance notes cannot exceed 500 characters");
    }
}
