using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace RoomixOS.Application.Auth.Request;

/// <summary>
/// Request model for updating an existing role
/// </summary>
public sealed record UpdateRoleRequest
{
    /// <summary>
    /// Name of the role
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Description of the role
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Department ID if this role belongs to a specific department (null for hotel-level roles)
    /// </summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>
    /// Hierarchy level for role management capabilities (higher numbers = higher authority)
    /// </summary>
    public int? HierarchyLevel { get; init; }

    /// <summary>
    /// Priority level for role sorting and display (higher numbers = higher priority)
    /// </summary>
    public int? Priority { get; init; }


    /// <summary>
    /// Whether the role is active
    /// </summary>
    public bool IsActive { get; init; } = true;
}

public sealed class UpdateRoleRequestValidator : AbstractValidator<UpdateRoleRequest>
{
    public UpdateRoleRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Role name is required")
            .MinimumLength(2)
            .WithMessage("Role name must be at least 2 characters long")
            .MaximumLength(100)
            .WithMessage("Role name cannot exceed 100 characters")
            .Matches(@"^[a-zA-Z0-9\s_-]+$")
            .WithMessage("Role name can only contain letters, numbers, spaces, underscores, and hyphens");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description cannot exceed 500 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.DepartmentId)
            .NotEqual(Guid.Empty)
            .WithMessage("Department ID must be a valid GUID")
            .When(x => x.DepartmentId.HasValue);

        RuleFor(x => x.HierarchyLevel)
            .InclusiveBetween(0, 2000)
            .WithMessage("Hierarchy level must be between 0 and 2000")
            .When(x => x.HierarchyLevel.HasValue);

        RuleFor(x => x.Priority)
            .InclusiveBetween(0, 2000)
            .WithMessage("Priority must be between 0 and 2000")
            .When(x => x.Priority.HasValue);

    }

}
