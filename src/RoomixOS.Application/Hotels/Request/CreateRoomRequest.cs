using FluentValidation;
using RoomixOS.Domain.Hotels.Enums;

namespace RoomixOS.Application.Hotels.Request;

public class CreateRoomRequest
{
    public Guid HotelId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int Floor { get; set; }
    public RoomType Type { get; set; }
    public RoomStatus Status { get; set; } = RoomStatus.Available;
    public decimal BaseRate { get; set; }
    public int MaxOccupancy { get; set; }
    public int Size { get; set; } // Room size in square feet/meters
    public string Description { get; set; } = string.Empty;
    public List<RoomAmenity> Amenities { get; set; } = new();
    public bool IsSmokingAllowed { get; set; } = false;
    public bool HasBalcony { get; set; } = false;
    public bool HasView { get; set; } = false;
    public string? SpecialInstructions { get; set; }
}

public class CreateRoomRequestValidator : AbstractValidator<CreateRoomRequest>
{
    public CreateRoomRequestValidator()
    {
        RuleFor(x => x.HotelId)
            .NotEmpty()
            .WithMessage("Hotel ID is required");

        RuleFor(x => x.RoomNumber)
            .NotEmpty()
            .WithMessage("Room number is required")
            .MaximumLength(10)
            .WithMessage("Room number cannot exceed 10 characters");

        RuleFor(x => x.Floor)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Floor must be 0 or greater")
            .LessThanOrEqualTo(100)
            .WithMessage("Floor cannot exceed 100");

        RuleFor(x => x.Type)
            .IsInEnum()
            .WithMessage("Invalid room type");

        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid room status");

        // RuleFor(x => x.BaseRate)
        //     .GreaterThan(0)
        //     .WithMessage("Base rate must be greater than 0")
        //     .LessThan(10000)
        //     .WithMessage("Base rate cannot exceed 10,000");

        RuleFor(x => x.MaxOccupancy)
            .GreaterThan(0)
            .WithMessage("Max occupancy must be greater than 0")
            .LessThanOrEqualTo(20)
            .WithMessage("Max occupancy cannot exceed 20");

        // RuleFor(x => x.Size)
        //     .GreaterThan(0)
        //     .WithMessage("Room size must be greater than 0")
        //     .LessThanOrEqualTo(10000)
        //     .WithMessage("Room size cannot exceed 10,000 square units");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description cannot exceed 500 characters");

        RuleFor(x => x.Amenities)
            .Must(amenities => amenities.Count <= 20)
            .WithMessage("Cannot have more than 20 amenities");

        RuleFor(x => x.SpecialInstructions)
            .MaximumLength(1000)
            .WithMessage("Special instructions cannot exceed 1000 characters");
    }
}

