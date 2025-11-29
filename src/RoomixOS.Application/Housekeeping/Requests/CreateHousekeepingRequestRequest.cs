using FluentValidation;
using RoomixOS.Domain.Housekeeping.Enums;

namespace RoomixOS.Application.Housekeeping.Requests;

/// <summary>
/// Request to create a housekeeping request (unified for both cleaning and amenity)
/// </summary>
public sealed class CreateHousekeepingRequestRequest
{
    /// <summary>
    /// Type of housekeeping request
    /// </summary>
    public RequestType RequestType { get; set; }

    /// <summary>
    /// Room ID where the request is made
    /// </summary>
    public Guid RoomId { get; set; }

    /// <summary>
    /// Priority of the request
    /// </summary>
    public RequestPriority Priority { get; set; } = RequestPriority.Normal;

    /// <summary>
    /// General notes for the request
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Cleaning-specific details (required when RequestType is Cleaning)
    /// </summary>
    public CleaningRequestDetails? Cleaning { get; set; }

    /// <summary>
    /// Amenity-specific details (required when RequestType is Amenity)
    /// </summary>
    public AmenityRequestDetails? Amenity { get; set; }
}

/// <summary>
/// Cleaning-specific request details
/// </summary>
public sealed class CleaningRequestDetails
{
    /// <summary>
    /// Type of cleaning requested
    /// </summary>
    public CleaningType CleaningType { get; set; }

    /// <summary>
    /// Scheduled time for cleaning (optional)
    /// </summary>
    public DateTime? ScheduledForUtc { get; set; }

    /// <summary>
    /// Special cleaning requests or instructions
    /// </summary>
    public string? SpecialRequests { get; set; }
}

/// <summary>
/// Amenity-specific request details
/// </summary>
public sealed class AmenityRequestDetails
{
    /// <summary>
    /// List of requested amenity items
    /// </summary>
    public List<string> RequestedItems { get; set; } = new();

    /// <summary>
    /// Additional notes for amenity request
    /// </summary>
    public string? Notes { get; set; }
}

/// <summary>
/// Validator for CleaningRequestDetails
/// </summary>
public sealed class CleaningRequestDetailsValidator : AbstractValidator<CleaningRequestDetails>
{
    public CleaningRequestDetailsValidator()
    {
        RuleFor(x => x.CleaningType)
            .IsInEnum()
            .WithMessage("Cleaning type must be valid");

        RuleFor(x => x.SpecialRequests)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.SpecialRequests))
            .WithMessage("Special requests cannot exceed 500 characters");
    }
}

/// <summary>
/// Validator for AmenityRequestDetails
/// </summary>
public sealed class AmenityRequestDetailsValidator : AbstractValidator<AmenityRequestDetails>
{
    public AmenityRequestDetailsValidator()
    {
        RuleFor(x => x.RequestedItems)
            .NotEmpty()
            .WithMessage("At least one requested item is required for amenity requests")
            .Must(items => items != null && items.Count <= 100)
            .WithMessage("Requested items list cannot exceed 100 items");

        RuleForEach(x => x.RequestedItems)
            .NotEmpty()
            .WithMessage("Each requested item cannot be empty");

        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.Notes))
            .WithMessage("Amenity notes cannot exceed 500 characters");
    }
}

/// <summary>
/// Validator for CreateHousekeepingRequestRequest
/// </summary>
public sealed class CreateHousekeepingRequestRequestValidator : AbstractValidator<CreateHousekeepingRequestRequest>
{
    public CreateHousekeepingRequestRequestValidator()
    {
        RuleFor(x => x.RequestType)
            .IsInEnum()
            .WithMessage("Request type must be valid");

        RuleFor(x => x.RoomId)
            .NotEmpty()
            .WithMessage("Room ID is required");

        RuleFor(x => x.Priority)
            .IsInEnum()
            .WithMessage("Priority must be valid");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrEmpty(x.Notes))
            .WithMessage("Notes cannot exceed 1000 characters");

        // Validate cleaning details when request type is Cleaning
        RuleFor(x => x.Cleaning)
            .NotNull()
            .When(x => x.RequestType == RequestType.Cleaning)
            .WithMessage("Cleaning details are required for cleaning requests");

        RuleFor(x => x.Cleaning!)
            .SetValidator(new CleaningRequestDetailsValidator())
            .When(x => x.RequestType == RequestType.Cleaning && x.Cleaning != null);

        // Validate amenity details when request type is Amenity
        RuleFor(x => x.Amenity)
            .NotNull()
            .When(x => x.RequestType == RequestType.Amenity)
            .WithMessage("Amenity details are required for amenity requests");

        RuleFor(x => x.Amenity!)
            .SetValidator(new AmenityRequestDetailsValidator())
            .When(x => x.RequestType == RequestType.Amenity && x.Amenity != null);

        // Ensure only one type of details is provided
        RuleFor(x => x.Cleaning)
            .Null()
            .When(x => x.RequestType == RequestType.Amenity)
            .WithMessage("Cleaning details should not be provided for amenity requests");

        RuleFor(x => x.Amenity)
            .Null()
            .When(x => x.RequestType == RequestType.Cleaning)
            .WithMessage("Amenity details should not be provided for cleaning requests");
    }
}
