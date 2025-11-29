using System.ComponentModel.DataAnnotations;
using FluentValidation;

namespace RoomixOS.Application.Hotels.Request;

/// <summary>
/// Request for guest check-in
/// </summary>
public class CheckInGuestRequest
{
    /// <summary>
    /// Hotel ID
    /// </summary>
    public Guid HotelId { get; set; }

    /// <summary>
    /// Room ID
    /// </summary>
    public Guid RoomId { get; set; }


    /// <summary>
    /// Guest's first name
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Guest's last name
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Guest's email address
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Guest's phone number
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Check-in date
    /// </summary>
    public DateTime CheckInDate { get; set; }

    /// <summary>
    /// Check-out date
    /// </summary>
    public DateTime CheckOutDate { get; set; }

    /// <summary>
    /// Number of guests
    /// </summary>
    public int GuestCount { get; set; } = 1;

    /// <summary>
    /// Special preferences or requests
    /// </summary>
    public string? SpecialPreferences { get; set; }

    /// <summary>
    /// Special requests or notes
    /// </summary>
    public string? SpecialRequests { get; set; }
}

/// <summary>
/// Validator for CheckInGuestRequest
/// </summary>
public class CheckInGuestRequestValidator : AbstractValidator<CheckInGuestRequest>
{
    public CheckInGuestRequestValidator()
    {
        // HotelId is set by the controller from route parameter, no validation needed
        // Note: HotelId validation is handled at the controller level

        RuleFor(x => x.RoomId)
            .NotEmpty()
            .WithMessage("Room ID is required");

        RuleFor(x => x.FirstName)
            .MaximumLength(100)
            .WithMessage("First name cannot exceed 100 characters");

        RuleFor(x => x.LastName)
            .MaximumLength(100)
            .WithMessage("Last name cannot exceed 100 characters");

        RuleFor(x => x.Email)
            .EmailAddress()
            .WithMessage("Invalid email format")
            .MaximumLength(255)
            .WithMessage("Email cannot exceed 255 characters")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^[\+]?[1-9][\d]{0,15}$")
            .WithMessage("Invalid phone number format")
            .MaximumLength(20)
            .WithMessage("Phone number cannot exceed 20 characters")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

        RuleFor(x => x.CheckInDate)
            .NotEmpty()
            .WithMessage("Check-in date is required")
            .GreaterThan(DateTime.Today.AddDays(-1))
            .WithMessage("Check-in date cannot be in the past");

        RuleFor(x => x.CheckOutDate)
            .NotEmpty()
            .WithMessage("Check-out date is required")
            .GreaterThan(x => x.CheckInDate)
            .WithMessage("Check-out date must be after check-in date");

        RuleFor(x => x.GuestCount)
            .GreaterThan(0)
            .WithMessage("Guest count must be greater than 0")
            .LessThanOrEqualTo(10)
            .WithMessage("Guest count cannot exceed 10");

        RuleFor(x => x.SpecialPreferences)
            .MaximumLength(1000)
            .WithMessage("Special preferences cannot exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.SpecialPreferences));

        RuleFor(x => x.SpecialRequests)
            .MaximumLength(1000)
            .WithMessage("Special requests cannot exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.SpecialRequests));
    }
}
