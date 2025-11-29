using FluentValidation;

namespace RoomixOS.Application.Tenant.Request;

/// <summary>
/// Request to record room cleaning
/// </summary>
public sealed record RecordCleaningRequest
{
    /// <summary>
    /// When the room was cleaned (defaults to current time if not specified)
    /// </summary>
    public DateTime? CleanedAt { get; init; }
}

/// <summary>
/// Validator for RecordCleaningRequest
/// </summary>
public sealed class RecordCleaningRequestValidator : AbstractValidator<RecordCleaningRequest>
{
    public RecordCleaningRequestValidator()
    {
        RuleFor(x => x.CleanedAt)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .When(x => x.CleanedAt.HasValue)
            .WithMessage("Cleaned date cannot be in the future");
    }
}
