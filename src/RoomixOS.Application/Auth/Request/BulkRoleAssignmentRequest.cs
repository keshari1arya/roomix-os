using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace RoomixOS.Application.Auth.Request;

/// <summary>
/// Request model for bulk role assignment to users
/// </summary>
public sealed record BulkRoleAssignmentRequest
{
    /// <summary>
    /// List of user IDs to assign the role to
    /// </summary>
    [Required]
    public required List<Guid> UserIds { get; init; }

    /// <summary>
    /// Role ID to assign
    /// </summary>
    [Required]
    public required Guid RoleId { get; init; }
}

/// <summary>
/// Validator for bulk role assignment to users
/// </summary>
public sealed class BulkRoleAssignmentRequestValidator : AbstractValidator<BulkRoleAssignmentRequest>
{
    public BulkRoleAssignmentRequestValidator()
    {
        RuleFor(x => x.UserIds)
            .NotNull()
            .WithMessage("User IDs list is required")
            .NotEmpty()
            .WithMessage("At least one user ID must be provided")
            .Must(ids => ids.Count <= 100)
            .WithMessage("Cannot assign role to more than 100 users at once")
            .Must(ids => ids.All(id => id != Guid.Empty))
            .WithMessage("All user IDs must be valid GUIDs")
            .Must(ids => ids.Count == ids.Distinct().Count())
            .WithMessage("Duplicate user IDs are not allowed");

        RuleFor(x => x.RoleId)
            .NotEmpty()
            .WithMessage("Role ID is required")
            .NotEqual(Guid.Empty)
            .WithMessage("Role ID must be a valid GUID");
    }
}
