using FluentValidation;

namespace RoomixOS.Application.Auth.Request;

/// <summary>
/// Request model for department listing with filters
/// </summary>
public sealed record GetDepartmentsRequest
{
    /// <summary>
    /// Search term to filter departments by name or description
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// Filter by department category
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Filter by active status
    /// </summary>
    public bool? IsActive { get; init; }

    /// <summary>
    /// Filter by operational department flag
    /// </summary>
    public bool? IsOperationalDepartment { get; init; }

    /// <summary>
    /// Filter by departments that require special permissions
    /// </summary>
    public bool? RequiresSpecialPermissions { get; init; }

    /// <summary>
    /// Include role count in response
    /// </summary>
    public bool IncludeRoleCount { get; init; } = true;

    /// <summary>
    /// Sort field
    /// </summary>
    public string SortBy { get; init; } = "DisplayOrder";

    /// <summary>
    /// Sort direction (asc/desc)
    /// </summary>
    public string SortDirection { get; init; } = "asc";
}

/// <summary>
/// Validator for GetDepartmentsRequest
/// </summary>
public sealed class GetDepartmentsRequestValidator : AbstractValidator<GetDepartmentsRequest>
{
    private static readonly string[] ValidCategories = { "Administrative", "Operational" };
    private static readonly string[] ValidSortFields = { "Name", "DisplayName", "Category", "DisplayOrder", "CreatedAt", "IsActive" };

    public GetDepartmentsRequestValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(100)
            .WithMessage("Search term cannot exceed 100 characters");

        RuleFor(x => x.Category)
            .Must(category => ValidCategories.Contains(category!, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Category must be either 'Administrative' or 'Operational'")
            .When(x => !string.IsNullOrWhiteSpace(x.Category));

        RuleFor(x => x.SortBy)
            .NotEmpty()
            .WithMessage("Sort field is required")
            .Must(x => ValidSortFields.Contains(x, StringComparer.OrdinalIgnoreCase))
            .WithMessage($"Sort field must be one of: {string.Join(", ", ValidSortFields)}");

        RuleFor(x => x.SortDirection)
            .NotEmpty()
            .WithMessage("Sort direction is required")
            .Must(x => new[] { "asc", "desc" }.Contains(x, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Sort direction must be 'asc' or 'desc'");
    }
}