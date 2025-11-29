using FluentValidation;
using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Application.Housekeeping.Requests;

/// <summary>
/// Request DTO for creating a cleaning request
/// </summary>
public class CreateCleaningRequest
{
    /// <summary>
    /// Room ID where cleaning is requested
    /// </summary>
    public Guid RoomId { get; set; }

    /// <summary>
    /// Type of cleaning service
    /// </summary>
    public CleaningType CleaningType { get; set; } = CleaningType.Standard;

    /// <summary>
    /// Special cleaning requests from guest (comma-separated values)
    /// Example: "Eco-friendly products, Quiet hours, Extra towels"
    /// </summary>
    public string? SpecialRequests { get; set; }

    /// <summary>
    /// Priority level (default: Normal = 2)
    /// Emergency = immediate response (24/7, additional charges)
    /// </summary>
    public RequestPriority Priority { get; set; } = RequestPriority.Normal;

    /// <summary>
    /// Scheduled time for cleaning (null for immediate)
    /// </summary>
    public DateTime? ScheduledForUtc { get; set; }

    /// <summary>
    /// Additional notes or special instructions
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Is this a recurring cleaning request?
    /// </summary>
    public bool IsRecurring { get; set; } = false;

    /// <summary>
    /// JSON pattern for recurring requests (only used if IsRecurring = true)
    /// </summary>
    public string? RecurrencePattern { get; set; }
}

/// <summary>
/// Validator for CreateCleaningRequest
/// </summary>
public class CreateCleaningRequestValidator : AbstractValidator<CreateCleaningRequest>
{
    public CreateCleaningRequestValidator()
    {
        RuleFor(x => x.RoomId)
            .NotEmpty()
            .WithMessage("Room ID is required");

        RuleFor(x => x.CleaningType)
            .IsInEnum()
            .WithMessage("Invalid cleaning type");

        RuleFor(x => x.Priority)
            .IsInEnum()
            .WithMessage("Invalid priority level");

        RuleFor(x => x.SpecialRequests)
            .MaximumLength(1000)
            .WithMessage("Special requests must be 1000 characters or less");

        RuleFor(x => x.ScheduledForUtc)
            .Must(scheduledTime => !scheduledTime.HasValue || scheduledTime.Value > DateTime.UtcNow.AddHours(2))
            .WithMessage("Scheduled cleaning must be at least 2 hours in advance")
            .When(x => x.ScheduledForUtc.HasValue && x.Priority != RequestPriority.Emergency);

        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .WithMessage("Notes cannot exceed 500 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));

        RuleFor(x => x.RecurrencePattern)
            .Must(BeValidJson)
            .WithMessage("Recurrence pattern must be valid JSON")
            .When(x => x.IsRecurring && !string.IsNullOrWhiteSpace(x.RecurrencePattern));
    }

    private static bool BeValidJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return true;

        try
        {
            System.Text.Json.JsonSerializer.Deserialize<object>(json);
            return true;
        }
        catch
        {
            return false;
        }
    }
}

