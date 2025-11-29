using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace RoomixOS.Application.Auth.Request;

/// <summary>
/// Request model for role listing with filters
/// </summary>
public sealed record GetRolesRequest
{
    /// <summary>
    /// Search term to filter roles by name or description
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// Filter by hotel ID
    /// </summary>
    public Guid? HotelId { get; init; }

    /// <summary>
    /// Filter by department ID
    /// </summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>
    /// Filter by active status
    /// </summary>
    public bool? IsActive { get; init; }

    /// <summary>
    /// Filter by hierarchy level range (minimum)
    /// </summary>
    public int? MinHierarchyLevel { get; init; }

    /// <summary>
    /// Filter by hierarchy level range (maximum)
    /// </summary>
    public int? MaxHierarchyLevel { get; init; }

    /// <summary>
    /// Include system roles in results
    /// </summary>
    public bool IncludeSystemRoles { get; init; } = true;

    /// <summary>
    /// Include hotel-level roles (roles without department)
    /// </summary>
    public bool IncludeHotelLevelRoles { get; init; } = true;

    /// <summary>
    /// Include department roles
    /// </summary>
    public bool IncludeDepartmentRoles { get; init; } = true;

    /// <summary>
    /// Sort field
    /// </summary>
    public string SortBy { get; init; } = "Priority";

    /// <summary>
    /// Sort direction (asc/desc)
    /// </summary>
    public string SortDirection { get; init; } = "desc";
}

/// <summary>
/// Validator for getting roles request
/// </summary>
public sealed class GetRolesRequestValidator : AbstractValidator<GetRolesRequest>
{
    public GetRolesRequestValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(100)
            .WithMessage("Search term cannot exceed 100 characters");

        RuleFor(x => x.HotelId)
            .NotEqual(Guid.Empty)
            .When(x => x.HotelId.HasValue)
            .WithMessage("Hotel ID must be a valid GUID when provided");

        RuleFor(x => x.DepartmentId)
            .NotEqual(Guid.Empty)
            .When(x => x.DepartmentId.HasValue)
            .WithMessage("Department ID must be a valid GUID when provided");

        RuleFor(x => x.MinHierarchyLevel)
            .InclusiveBetween(0, 2000)
            .When(x => x.MinHierarchyLevel.HasValue)
            .WithMessage("Minimum hierarchy level must be between 0 and 2000");

        RuleFor(x => x.MaxHierarchyLevel)
            .InclusiveBetween(0, 2000)
            .When(x => x.MaxHierarchyLevel.HasValue)
            .WithMessage("Maximum hierarchy level must be between 0 and 2000")
            .GreaterThanOrEqualTo(x => x.MinHierarchyLevel)
            .When(x => x.MaxHierarchyLevel.HasValue && x.MinHierarchyLevel.HasValue)
            .WithMessage("Maximum hierarchy level must be greater than or equal to minimum hierarchy level");

        RuleFor(x => x.SortBy)
            .NotEmpty()
            .WithMessage("Sort field is required")
            .Must(x => new[] { "Name", "CreatedAt", "IsActive", "Priority", "HierarchyLevel", "DepartmentId" }.Contains(x, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Sort field must be one of: Name, CreatedAt, IsActive, Priority, HierarchyLevel, DepartmentId");

        RuleFor(x => x.SortDirection)
            .NotEmpty()
            .WithMessage("Sort direction is required")
            .Must(x => new[] { "asc", "desc" }.Contains(x, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Sort direction must be 'asc' or 'desc'");
    }
}
