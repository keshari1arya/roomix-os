using FluentValidation;
using RoomixOS.Domain.Laundry.Enums;

namespace RoomixOS.Application.Laundry.Request;

/// <summary>
/// Request to create a new laundry service request
/// </summary>
public sealed class CreateLaundryRequestRequest
{
    /// <summary>
    /// Room ID where the request is made
    /// </summary>
    public Guid RoomId { get; set; }

    /// <summary>
    /// Type of laundry service requested
    /// </summary>
    public LaundryServiceType ServiceType { get; set; }

    /// <summary>
    /// Express service option selected
    /// </summary>
    public LaundryExpressOption ExpressOption { get; set; }

    /// <summary>
    /// Scheduled pickup time (2-hour window)
    /// </summary>
    public DateTime? PickupScheduledFor { get; set; }

    /// <summary>
    /// Special care instructions for delicate items
    /// </summary>
    public string? SpecialCareInstructions { get; set; }

    /// <summary>
    /// List of items in this laundry request
    /// </summary>
    public List<LaundryItemRequest> Items { get; set; } = new();

    /// <summary>
    /// General notes for the request
    /// </summary>
    public string? Notes { get; set; }
}

/// <summary>
/// Validator for CreateLaundryRequestRequest
/// </summary>
public sealed class CreateLaundryRequestRequestValidator : AbstractValidator<CreateLaundryRequestRequest>
{
    public CreateLaundryRequestRequestValidator()
    {
        RuleFor(x => x.RoomId)
            .NotEmpty()
            .WithMessage("Room ID is required");

        RuleFor(x => x.ServiceType)
            .IsInEnum()
            .WithMessage("Service type must be valid");

        RuleFor(x => x.ExpressOption)
            .IsInEnum()
            .WithMessage("Express option must be valid");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("At least one item is required")
            .Must(items => items != null && items.Count <= 100)
            .WithMessage("Cannot exceed 100 items per request");

        RuleForEach(x => x.Items)
            .SetValidator(new LaundryItemRequestValidator());

        // Express service validation: max 15 items for express orders
        RuleFor(x => x.Items)
            .Must(items => items == null || items.Sum(i => i.Quantity) <= 15)
            .When(x => x.ExpressOption == LaundryExpressOption.TwoHour || x.ExpressOption == LaundryExpressOption.SameDay)
            .WithMessage("Express orders (2-hour and same-day) cannot exceed 15 items total");

        // Express service time window validation: 6 AM - 10 PM
        RuleFor(x => x.PickupScheduledFor)
            .Must(BeWithinExpressHours)
            .When(x => x.ExpressOption == LaundryExpressOption.TwoHour || x.ExpressOption == LaundryExpressOption.SameDay)
            .WithMessage("Express services are only available between 6 AM and 10 PM");

        RuleFor(x => x.SpecialCareInstructions)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrEmpty(x.SpecialCareInstructions))
            .WithMessage("Special care instructions cannot exceed 1000 characters");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrEmpty(x.Notes))
            .WithMessage("Notes cannot exceed 1000 characters");
    }

    private static bool BeWithinExpressHours(DateTime? scheduledTime)
    {
        if (!scheduledTime.HasValue)
            return false;

        var time = scheduledTime.Value.TimeOfDay;
        var startTime = new TimeSpan(6, 0, 0); // 6 AM
        var endTime = new TimeSpan(22, 0, 0); // 10 PM

        return time >= startTime && time <= endTime;
    }
}

