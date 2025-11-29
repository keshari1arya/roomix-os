using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace RoomixOS.Application.Auth.Request;

/// <summary>
/// Request model for creating a new department
/// </summary>
public sealed record CreateDepartmentRequest
{
    /// <summary>
    /// Department name (unique identifier for code reference)
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public required string Name { get; init; }

    /// <summary>
    /// Human-readable display name for the department
    /// </summary>
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public required string DisplayName { get; init; }

    /// <summary>
    /// Optional description of the department's function
    /// </summary>
    [StringLength(500)]
    public string? Description { get; init; }

    /// <summary>
    /// Department category (e.g., "Operational", "Administrative")
    /// </summary>
    [Required]
    [StringLength(50)]
    public required string Category { get; init; }

    /// <summary>
    /// Optional icon name for UI representation
    /// </summary>
    [StringLength(50)]
    public string? Icon { get; init; }

    /// <summary>
    /// Optional color code for UI representation
    /// </summary>
    [StringLength(7)]
    [RegularExpression(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "Color must be a valid hex color code (e.g., #FF5733)")]
    public string? Color { get; init; }

    /// <summary>
    /// Indicates if this is an operational department (vs. administrative)
    /// </summary>
    public bool IsOperationalDepartment { get; init; }

    /// <summary>
    /// Indicates if this department requires special permissions for access
    /// </summary>
    public bool RequiresSpecialPermissions { get; init; }

    /// <summary>
    /// Display order for UI sorting
    /// </summary>
    [Range(0, 9999)]
    public int DisplayOrder { get; init; }

    /// <summary>
    /// Whether the department is active
    /// </summary>
    public bool IsActive { get; init; } = true;
}

/// <summary>
/// Validator for CreateDepartmentRequest
/// </summary>
public sealed class CreateDepartmentRequestValidator : AbstractValidator<CreateDepartmentRequest>
{
    private static readonly string[] ValidCategories = { "Administrative", "Operational" };

    public CreateDepartmentRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Department name is required")
            .Length(2, 100)
            .WithMessage("Department name must be between 2 and 100 characters")
            .Matches(@"^[a-zA-Z0-9_]+$")
            .WithMessage("Department name can only contain letters, numbers, and underscores (no spaces)");

        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .WithMessage("Display name is required")
            .Length(2, 150)
            .WithMessage("Display name must be between 2 and 150 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description cannot exceed 500 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.Category)
            .NotEmpty()
            .WithMessage("Category is required")
            .Must(category => ValidCategories.Contains(category, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Category must be either 'Administrative' or 'Operational'");

        RuleFor(x => x.Icon)
            .MaximumLength(50)
            .WithMessage("Icon name cannot exceed 50 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Icon));

        RuleFor(x => x.Color)
            .Matches(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$")
            .WithMessage("Color must be a valid hex color code (e.g., #FF5733)")
            .When(x => !string.IsNullOrWhiteSpace(x.Color));

        RuleFor(x => x.DisplayOrder)
            .InclusiveBetween(0, 9999)
            .WithMessage("Display order must be between 0 and 9999");
    }
}