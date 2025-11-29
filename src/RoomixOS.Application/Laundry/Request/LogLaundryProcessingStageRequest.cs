using FluentValidation;
using RoomixOS.Domain.Laundry.Enums;

namespace RoomixOS.Application.Laundry.Request;

/// <summary>
/// Request to log a processing stage for a laundry request
/// </summary>
public sealed class LogLaundryProcessingStageRequest
{
    public ProcessingStage Stage { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// Validator for LogLaundryProcessingStageRequest
/// </summary>
public sealed class LogLaundryProcessingStageRequestValidator : AbstractValidator<LogLaundryProcessingStageRequest>
{
    public LogLaundryProcessingStageRequestValidator()
    {
        RuleFor(x => x.Stage)
            .IsInEnum()
            .WithMessage("Processing stage must be valid");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrEmpty(x.Notes))
            .WithMessage("Notes cannot exceed 1000 characters");
    }
}

