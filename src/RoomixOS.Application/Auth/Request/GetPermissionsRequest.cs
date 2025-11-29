using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace RoomixOS.Application.Auth.Request;

/// <summary>
/// Request model for permission listing with filters
/// </summary>
public sealed record GetPermissionsRequest
{
    /// <summary>
    /// Search term to filter permissions by name, description, resource, or action
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// Filter by resource name
    /// </summary>
    public string? Resource { get; init; }

    /// <summary>
    /// Filter by action name
    /// </summary>
    public string? Action { get; init; }

    /// <summary>
    /// Sort field (Name, Resource, Action, CreatedAt)
    /// </summary>
    public string SortBy { get; init; } = "Resource";

    /// <summary>
    /// Sort direction (asc/desc)
    /// </summary>
    public string SortDirection { get; init; } = "asc";

    /// <summary>
    /// Page number (for pagination)
    /// </summary>
    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    /// <summary>
    /// Page size (for pagination, max 100)
    /// </summary>
    [Range(1, 100)]
    public int PageSize { get; init; } = 10;
}

/// <summary>
/// Validator for getting permissions request
/// </summary>
public sealed class GetPermissionsRequestValidator : AbstractValidator<GetPermissionsRequest>
{
    public GetPermissionsRequestValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(100)
            .WithMessage("Search term cannot exceed 100 characters");

        RuleFor(x => x.Resource)
            .MaximumLength(100)
            .WithMessage("Resource filter cannot exceed 100 characters");

        RuleFor(x => x.Action)
            .MaximumLength(50)
            .WithMessage("Action filter cannot exceed 50 characters");

        RuleFor(x => x.SortBy)
            .NotEmpty()
            .WithMessage("Sort field is required")
            .Must(x => new[] { "Name", "Resource", "Action", "CreatedAt" }.Contains(x, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Sort field must be one of: Name, Resource, Action, CreatedAt");

        RuleFor(x => x.SortDirection)
            .NotEmpty()
            .WithMessage("Sort direction is required")
            .Must(x => new[] { "asc", "desc" }.Contains(x, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Sort direction must be 'asc' or 'desc'");

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page number must be at least 1");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Page size must be between 1 and 100");
    }
}

