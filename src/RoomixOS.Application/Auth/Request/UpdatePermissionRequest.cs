using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace RoomixOS.Application.Auth.Request;

/// <summary>
/// Request model for updating an existing permission
/// </summary>
public sealed record UpdatePermissionRequest
{
    /// <summary>
    /// Name of the permission
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public required string Name { get; init; }

    /// <summary>
    /// Description of the permission
    /// </summary>
    [StringLength(500)]
    public string? Description { get; init; }

    /// <summary>
    /// Resource this permission applies to (e.g., "Users", "Roles", "Hotels")
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public required string Resource { get; init; }

    /// <summary>
    /// Action this permission allows (e.g., "View", "Create", "Update", "Delete")
    /// </summary>
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public required string Action { get; init; }
}

public sealed class UpdatePermissionRequestValidator : AbstractValidator<UpdatePermissionRequest>
{
    public UpdatePermissionRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Permission name is required")
            .MinimumLength(2)
            .WithMessage("Permission name must be at least 2 characters long")
            .MaximumLength(100)
            .WithMessage("Permission name cannot exceed 100 characters")
            .Matches(@"^[a-zA-Z0-9\s_-]+$")
            .WithMessage("Permission name can only contain letters, numbers, spaces, underscores, and hyphens");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description cannot exceed 500 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.Resource)
            .NotEmpty()
            .WithMessage("Resource is required")
            .MinimumLength(2)
            .WithMessage("Resource must be at least 2 characters long")
            .MaximumLength(100)
            .WithMessage("Resource cannot exceed 100 characters")
            .Matches(@"^[a-zA-Z0-9\s_-]+$")
            .WithMessage("Resource can only contain letters, numbers, spaces, underscores, and hyphens");

        RuleFor(x => x.Action)
            .NotEmpty()
            .WithMessage("Action is required")
            .MinimumLength(2)
            .WithMessage("Action must be at least 2 characters long")
            .MaximumLength(50)
            .WithMessage("Action cannot exceed 50 characters")
            .Matches(@"^[a-zA-Z0-9\s_-]+$")
            .WithMessage("Action can only contain letters, numbers, spaces, underscores, and hyphens");
    }
}

