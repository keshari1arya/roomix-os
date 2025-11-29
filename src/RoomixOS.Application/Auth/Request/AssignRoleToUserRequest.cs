using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace RoomixOS.Application.Auth.Request;

/// <summary>
/// Request model for assigning a role to a user
/// </summary>
public sealed record AssignRoleToUserRequest
{
    /// <summary>
    /// Name of the role to assign
    /// </summary>
    [Required]
    public required string RoleName { get; init; }
    
    /// <summary>
    /// Optional reason for the role assignment
    /// </summary>
    public string? Reason { get; init; }
}

/// <summary>
/// Validator for assigning role to user request
/// </summary>
public sealed class AssignRoleToUserRequestValidator : AbstractValidator<AssignRoleToUserRequest>
{
    public AssignRoleToUserRequestValidator()
    {
        RuleFor(x => x.RoleName)
            .NotEmpty()
            .WithMessage("Role name is required")
            .MaximumLength(100)
            .WithMessage("Role name cannot exceed 100 characters");

        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Reason))
            .WithMessage("Reason cannot exceed 500 characters");
    }
}