using FluentValidation;

namespace RoomixOS.Application.Hotels.Request;

/// <summary>
/// Request to record room cleaning
/// </summary>
public class RecordCleaningRequest
{
    /// <summary>
    /// When the room was cleaned (optional, defaults to current time)
    /// </summary>
    public DateTime? CleanedAt { get; set; }
}

/// <summary>
/// Validator for RecordCleaningRequest
/// </summary>
public class RecordCleaningRequestValidator : AbstractValidator<RecordCleaningRequest>
{
    public RecordCleaningRequestValidator()
    {
        RuleFor(x => x.CleanedAt)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .When(x => x.CleanedAt.HasValue)
            .WithMessage("Cleaning date cannot be in the future");
    }
}

