using FluentValidation;
using RoomixOS.Domain.Laundry.Enums;

namespace RoomixOS.Application.Laundry.Request;

/// <summary>
/// Request to update laundry request status
/// </summary>
public sealed class UpdateLaundryRequestStatusRequest
{
    /// <summary>
    /// New status for the request
    /// </summary>
    public LaundryRequestStatus Status { get; set; }

    /// <summary>
    /// Notes about the status change
    /// </summary>
    public string? Notes { get; set; }
}

/// <summary>
/// Validator for UpdateLaundryRequestStatusRequest
/// </summary>
public sealed class UpdateLaundryRequestStatusRequestValidator : AbstractValidator<UpdateLaundryRequestStatusRequest>
{
    public UpdateLaundryRequestStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Status must be valid");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrEmpty(x.Notes))
            .WithMessage("Notes cannot exceed 1000 characters");
    }
}

