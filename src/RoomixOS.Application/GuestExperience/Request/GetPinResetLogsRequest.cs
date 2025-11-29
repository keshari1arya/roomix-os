using RoomixOS.Domain.GuestExperience.Enums;
using FluentValidation;

namespace RoomixOS.Application.GuestExperience.Request;

/// <summary>
/// Request to get PIN reset logs with filters and pagination
/// </summary>
public class GetPinResetLogsRequest
{
    /// <summary>
    /// Filter by guest ID
    /// </summary>
    public Guid? GuestId { get; set; }

    /// <summary>
    /// Filter by reset type
    /// </summary>
    public PinResetType? ResetType { get; set; }

    /// <summary>
    /// Filter by staff user ID who performed the reset
    /// </summary>
    public Guid? ResetByUserId { get; set; }

    /// <summary>
    /// Filter from date (inclusive)
    /// </summary>
    public DateTime? DateFrom { get; set; }

    /// <summary>
    /// Filter to date (inclusive)
    /// </summary>
    public DateTime? DateTo { get; set; }

    /// <summary>
    /// Page number (1-based)
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Page size (max 100)
    /// </summary>
    public int PageSize { get; set; } = 20;
}

/// <summary>
/// Validator for GetPinResetLogsRequest
/// </summary>
public class GetPinResetLogsRequestValidator : AbstractValidator<GetPinResetLogsRequest>
{
    public GetPinResetLogsRequestValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage("Page number must be greater than 0");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .WithMessage("Page size must be greater than 0")
            .LessThanOrEqualTo(100)
            .WithMessage("Page size cannot exceed 100");

        RuleFor(x => x.DateTo)
            .GreaterThanOrEqualTo(x => x.DateFrom)
            .WithMessage("DateTo must be greater than or equal to DateFrom")
            .When(x => x.DateFrom.HasValue && x.DateTo.HasValue);
    }
}

