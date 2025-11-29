using FluentValidation;

namespace RoomixOS.Application.Housekeeping.Requests;

/// <summary>
/// Request DTO for requesting specific amenities for a room
/// </summary>
public class CreateAmenityRequest
{
    /// <summary>
    /// Room ID where amenities should be delivered
    /// </summary>
    public Guid RoomId { get; set; }

    /// <summary>
    /// Items requested by guest (comma-separated values)
    /// Example: "Bath Towel, Pool Towel, Shampoo, Toilet Paper"
    /// </summary>
    public string RequestedItems { get; set; } = string.Empty;

    /// <summary>
    /// Special instructions or notes
    /// </summary>
    public string? Notes { get; set; }
}

/// <summary>
/// Validator for CreateAmenityRequest
/// </summary>
public class CreateAmenityRequestValidator : AbstractValidator<CreateAmenityRequest>
{
    public CreateAmenityRequestValidator()
    {
        RuleFor(x => x.RoomId)
            .NotEmpty()
            .WithMessage("Room ID is required");

        RuleFor(x => x.RequestedItems)
            .NotEmpty()
            .WithMessage("At least one item must be requested")
            .MaximumLength(2000)
            .WithMessage("Requested items must be 2000 characters or less");

        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .WithMessage("Notes cannot exceed 500 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}

