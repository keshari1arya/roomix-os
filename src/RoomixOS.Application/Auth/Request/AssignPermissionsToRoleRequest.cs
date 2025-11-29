using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace RoomixOS.Application.Auth.Request;

/// <summary>
/// Request model for assigning permissions to a role
/// </summary>
public sealed record AssignPermissionsToRoleRequest
{
    /// <summary>
    /// List of permission IDs to assign
    /// </summary>
    [Required]
    public required List<Guid> PermissionIds { get; init; }
}

/// <summary>
/// Validator for assigning permissions to a role
/// </summary>
public sealed class AssignPermissionsToRoleRequestValidator : AbstractValidator<AssignPermissionsToRoleRequest>
{
    public AssignPermissionsToRoleRequestValidator()
    {
        RuleFor(x => x.PermissionIds)
            .NotNull()
            .WithMessage("Permission IDs list is required")
            .NotEmpty()
            .WithMessage("At least one permission ID must be provided")
            .Must(ids => ids.All(id => id != Guid.Empty))
            .WithMessage("All permission IDs must be valid GUIDs")
            .Must(ids => ids.Count == ids.Distinct().Count())
            .WithMessage("Duplicate permission IDs are not allowed");
    }
}
