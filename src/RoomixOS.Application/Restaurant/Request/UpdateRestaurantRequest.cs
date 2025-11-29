using FluentValidation;
using RoomixOS.Domain.Restaurant.Enums;

namespace RoomixOS.Application.Restaurant.Request;

/// <summary>
/// Request DTO for updating an existing restaurant
/// </summary>
public class UpdateRestaurantRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Code { get; set; } = string.Empty;
    public RestaurantType Type { get; set; }
    public CuisineType CuisineType { get; set; }
    public TimeOnly? OpeningTime { get; set; }
    public TimeOnly? ClosingTime { get; set; }
    public string? OperatingDays { get; set; }
    public int SeatingCapacity { get; set; }
    public string? Location { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public Guid? ImageAssetId { get; set; }
    public Guid? LogoAssetId { get; set; }
    public int DisplayOrder { get; set; }
    public bool AcceptsReservations { get; set; }
    public bool AllowsRoomService { get; set; }
    
    /// <summary>
    /// Applies the update request to the restaurant entity
    /// </summary>
    public void Apply(RoomixOS.Domain.Restaurant.Entities.Restaurant restaurant)
    {
        restaurant.Name = Name;
        restaurant.Description = Description;
        restaurant.Code = Code;
        restaurant.Type = Type;
        restaurant.CuisineType = CuisineType;
        restaurant.OpeningTime = OpeningTime;
        restaurant.ClosingTime = ClosingTime;
        restaurant.OperatingDays = OperatingDays;
        restaurant.SeatingCapacity = SeatingCapacity;
        restaurant.Location = Location;
        restaurant.ContactPhone = ContactPhone;
        restaurant.ContactEmail = ContactEmail;
        restaurant.ImageAssetId = ImageAssetId;
        restaurant.LogoAssetId = LogoAssetId;
        restaurant.DisplayOrder = DisplayOrder;
        restaurant.AcceptsReservations = AcceptsReservations;
        restaurant.AllowsRoomService = AllowsRoomService;
    }
}

/// <summary>
/// Validator for UpdateRestaurantRequest
/// </summary>
public class UpdateRestaurantRequestValidator : AbstractValidator<UpdateRestaurantRequest>
{
    public UpdateRestaurantRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Restaurant name is required")
            .MaximumLength(200)
            .WithMessage("Restaurant name cannot exceed 200 characters");
            
        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage("Restaurant code is required")
            .MaximumLength(20)
            .WithMessage("Restaurant code cannot exceed 20 characters")
            .Matches("^[A-Z0-9_-]+$")
            .WithMessage("Restaurant code can only contain uppercase letters, numbers, hyphens, and underscores");
            
        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Description cannot exceed 1000 characters");
            
        RuleFor(x => x.Type)
            .IsInEnum()
            .WithMessage("Invalid restaurant type");
            
        RuleFor(x => x.CuisineType)
            .IsInEnum()
            .WithMessage("Invalid cuisine type");
            
        RuleFor(x => x.SeatingCapacity)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Seating capacity cannot be negative");
            
        RuleFor(x => x.Location)
            .MaximumLength(200)
            .WithMessage("Location cannot exceed 200 characters");
            
        RuleFor(x => x.ContactPhone)
            .MaximumLength(50)
            .WithMessage("Contact phone cannot exceed 50 characters");
            
        RuleFor(x => x.ContactEmail)
            .MaximumLength(200)
            .WithMessage("Contact email cannot exceed 200 characters")
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.ContactEmail))
            .WithMessage("Invalid email format");
            
        RuleFor(x => x.ImageAssetId)
            .NotEmpty()
            .When(x => x.ImageAssetId.HasValue)
            .WithMessage("Image asset ID must be a valid GUID");
            
        RuleFor(x => x.LogoAssetId)
            .NotEmpty()
            .When(x => x.LogoAssetId.HasValue)
            .WithMessage("Logo asset ID must be a valid GUID");
            
        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Display order cannot be negative");
            
        RuleFor(x => x.OperatingDays)
            .MaximumLength(200)
            .WithMessage("Operating days cannot exceed 200 characters");
        
        // Custom validation for operating hours
        RuleFor(x => x)
            .Must(x => !x.OpeningTime.HasValue || !x.ClosingTime.HasValue || x.OpeningTime.Value < x.ClosingTime.Value)
            .WithMessage("Opening time must be earlier than closing time")
            .WithName("OperatingHours");
    }
    
}