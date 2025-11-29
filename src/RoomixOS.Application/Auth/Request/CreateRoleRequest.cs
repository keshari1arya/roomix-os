using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace RoomixOS.Application.Auth.Request;

/// <summary>
/// Request model for creating a new role
/// </summary>
public sealed record CreateRoleRequest
{
    /// <summary>
    /// Name of the role
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public required string Name { get; init; }

    /// <summary>
    /// Description of the role
    /// </summary>
    [StringLength(500)]
    public string? Description { get; init; }

    /// <summary>
    /// Department ID if this role belongs to a specific department (null for hotel-level roles)
    /// </summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>
    /// Hotel ID if this is a hotel-specific role
    /// </summary>
    public Guid? HotelId { get; init; }

    /// <summary>
    /// Hierarchy level for role management capabilities (higher numbers = higher authority)
    /// </summary>
    [Range(0, 2000, ErrorMessage = "Hierarchy level must be between 0 and 2000")]
    public int HierarchyLevel { get; init; }

    /// <summary>
    /// Priority level for role sorting and display (higher numbers = higher priority)
    /// </summary>
    [Range(0, 2000, ErrorMessage = "Priority must be between 0 and 2000")]
    public int Priority { get; init; }

    /// <summary>
    /// List of role IDs that this role can manage (subordinate roles)
    /// </summary>

    /// <summary>
    /// Whether the role is active
    /// </summary>
    public bool IsActive { get; init; } = true;

    /// <summary>
    /// List of permission IDs to assign to this role
    /// </summary>
    public List<Guid> PermissionIds { get; init; } = [];
}

public sealed class CreateRoleRequestValidator : AbstractValidator<CreateRoleRequest>
{
    public CreateRoleRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Role name is required")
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
            .WithMessage("Hierarchy level must be between 0 and 2000");

        RuleFor(x => x.Priority)
            .InclusiveBetween(0, 2000)
            .WithMessage("Priority must be between 0 and 2000");


        RuleFor(x => x.PermissionIds)
            .Must(HaveUniquePermissions)
            .WithMessage("Permission IDs must be unique")
            .When(x => x.PermissionIds.Any());

        RuleForEach(x => x.PermissionIds)
            .NotEmpty()
            .WithMessage("Permission ID cannot be empty");
    }

    private static bool HaveUniquePermissions(List<Guid> permissionIds)
    {
        return permissionIds.Count == permissionIds.Distinct().Count();
    }

}
