using RoomixOS.Domain.GuestExperience.Enums;
using FluentValidation;

namespace RoomixOS.Application.Hotels.Request;

/// <summary>
/// Request to get a list of guests with filters and pagination
/// </summary>
public class GetGuestsRequest
{
    /// <summary>
    /// Filter by guest status
    /// </summary>
    public GuestStatus? Status { get; set; }

    /// <summary>
    /// Filter by room ID
    /// </summary>
    public Guid? RoomId { get; set; }

    /// <summary>
    /// Search term for name, email, or phone
    /// </summary>
    public string? SearchTerm { get; set; }

    /// <summary>
    /// Page number (1-based)
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Page size
    /// </summary>
    public int PageSize { get; set; } = 50;
}

/// <summary>
/// Validator for GetGuestsRequest
/// </summary>
public class GetGuestsRequestValidator : AbstractValidator<GetGuestsRequest>
{
    public GetGuestsRequestValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage("Page number must be greater than 0");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .WithMessage("Page size must be greater than 0")
            .LessThanOrEqualTo(100)
            .WithMessage("Page size cannot exceed 100");

        RuleFor(x => x.SearchTerm)
            .MaximumLength(200)
            .WithMessage("Search term cannot exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.SearchTerm));
    }
}

