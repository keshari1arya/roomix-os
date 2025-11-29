using FluentValidation;
using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.Application.Hotels.Request;

/// <summary>
/// Request for bulk room creation with pattern-based room numbering
/// </summary>
public class BulkCreateRoomsRequest
{
    /// <summary>
    /// Common properties applied to all rooms being created
    /// </summary>
    public BulkRoomCommonProperties CommonProperties { get; set; } = new();

    /// <summary>
    /// Room number pattern definition
    /// </summary>
    public RoomNumberPattern RoomNumberPattern { get; set; } = new();
}

/// <summary>
/// Common properties shared by all rooms in a bulk creation
/// </summary>
public class BulkRoomCommonProperties
{
    public RoomType Type { get; set; }
    public RoomStatus Status { get; set; } = RoomStatus.Available;
    public List<RoomAmenity> Amenities { get; set; } = new();
    public int MaxOccupancy { get; set; } = 2;
    public decimal BaseRate { get; set; } = 0;
    public string Currency { get; set; } = "USD";
    public int Floor { get; set; } = 1;
    public string Description { get; set; } = string.Empty;
    public int? Size { get; set; } // Room size in square feet/meters
    public bool IsSmokingAllowed { get; set; } = false;
    public bool HasBalcony { get; set; } = false;
    public bool HasView { get; set; } = false;
    public string? SpecialInstructions { get; set; }
}

/// <summary>
/// Room number pattern for generating room numbers
/// </summary>
public class RoomNumberPattern
{
    /// <summary>
    /// Prefix for room numbers (e.g., "1" for "101", "102", etc.)
    /// </summary>
    public string Prefix { get; set; } = string.Empty;

    /// <summary>
    /// Starting number in the sequence
    /// </summary>
    public int Start { get; set; }

    /// <summary>
    /// Ending number in the sequence
    /// </summary>
    public int End { get; set; }

    /// <summary>
    /// Optional suffix for alphanumeric patterns (e.g., "A" for "2A", "2B", etc.)
    /// </summary>
    public string? Suffix { get; set; }

    /// <summary>
    /// Pattern format type
    /// </summary>
    public RoomNumberPatternFormat Format { get; set; } = RoomNumberPatternFormat.Numeric;
}

/// <summary>
/// Room number pattern format
/// </summary>
public enum RoomNumberPatternFormat
{
    /// <summary>
    /// Numeric pattern: Prefix + Start-End (e.g., "1" + 1-50 = "101", "102", ..., "150")
    /// </summary>
    Numeric = 0,

    /// <summary>
    /// Alphanumeric pattern: Prefix + Suffix + Start-End (e.g., "2" + "A" + 1-26 = "2A", "2B", ..., "2Z")
    /// </summary>
    Alphanumeric = 1
}

public class BulkCreateRoomsRequestValidator : AbstractValidator<BulkCreateRoomsRequest>
{
    private const int MaxBatchSize = 1000;

    public BulkCreateRoomsRequestValidator()
    {
        RuleFor(x => x.CommonProperties)
            .NotNull()
            .WithMessage("Common properties are required");

        RuleFor(x => x.RoomNumberPattern)
            .NotNull()
            .WithMessage("Room number pattern is required");

        // Validate common properties
        RuleFor(x => x.CommonProperties.Type)
            .IsInEnum()
            .WithMessage("Invalid room type");

        RuleFor(x => x.CommonProperties.Status)
            .IsInEnum()
            .WithMessage("Invalid room status");

        RuleFor(x => x.CommonProperties.Floor)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Floor must be 0 or greater")
            .LessThanOrEqualTo(100)
            .WithMessage("Floor cannot exceed 100");

        RuleFor(x => x.CommonProperties.MaxOccupancy)
            .GreaterThan(0)
            .WithMessage("Max occupancy must be greater than 0")
            .LessThanOrEqualTo(20)
            .WithMessage("Max occupancy cannot exceed 20");

        RuleFor(x => x.CommonProperties.Description)
            .MaximumLength(500)
            .WithMessage("Description cannot exceed 500 characters");

        RuleFor(x => x.CommonProperties.Amenities)
            .Must(amenities => amenities.Count <= 20)
            .WithMessage("Cannot have more than 20 amenities");

        RuleFor(x => x.CommonProperties.SpecialInstructions)
            .MaximumLength(1000)
            .When(x => x.CommonProperties.SpecialInstructions != null)
            .WithMessage("Special instructions cannot exceed 1000 characters");

        // Validate room number pattern
        RuleFor(x => x.RoomNumberPattern.Prefix)
            .NotEmpty()
            .WithMessage("Room number prefix is required")
            .MaximumLength(10)
            .WithMessage("Prefix cannot exceed 10 characters");

        RuleFor(x => x.RoomNumberPattern.Start)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Start number must be 0 or greater");

        RuleFor(x => x.RoomNumberPattern.End)
            .GreaterThanOrEqualTo(x => x.RoomNumberPattern.Start)
            .WithMessage("End number must be greater than or equal to start number");

        RuleFor(x => x.RoomNumberPattern)
            .Must(pattern => CalculateRoomCount(pattern) <= MaxBatchSize)
            .WithMessage($"Cannot create more than {MaxBatchSize} rooms in a single batch");

        RuleFor(x => x.RoomNumberPattern)
            .Must(pattern => CalculateRoomCount(pattern) > 0)
            .WithMessage("Pattern must generate at least one room number");

        RuleFor(x => x.RoomNumberPattern.Format)
            .IsInEnum()
            .WithMessage("Invalid pattern format");

        // Alphanumeric validation
        RuleFor(x => x.RoomNumberPattern.Suffix)
            .NotEmpty()
            .When(x => x.RoomNumberPattern.Format == RoomNumberPatternFormat.Alphanumeric)
            .WithMessage("Suffix is required for alphanumeric patterns");

        RuleFor(x => x.RoomNumberPattern.Suffix)
            .MaximumLength(5)
            .When(x => x.RoomNumberPattern.Suffix != null)
            .WithMessage("Suffix cannot exceed 5 characters");
    }

    private static int CalculateRoomCount(RoomNumberPattern pattern)
    {
        if (pattern.Format == RoomNumberPatternFormat.Numeric)
        {
            return pattern.End - pattern.Start + 1;
        }
        else // Alphanumeric
        {
            // Each letter (A-Z) represents 26 values
            // Calculate how many full cycles and partial cycles
            var totalValues = pattern.End - pattern.Start + 1;
            return totalValues;
        }
    }
}

