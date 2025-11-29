using FluentValidation;
using RoomixOS.Domain.Common.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace RoomixOS.Application.Auth.Request;

/// <summary>
/// Request model for creating a new user with role assignment
/// </summary>
public sealed record CreateUserRequest
{
    /// <summary>
    /// User's first name
    /// </summary>
    [Required]
    public required string FirstName { get; init; }

    /// <summary>
    /// User's last name
    /// </summary>
    [Required]
    public required string LastName { get; init; }

    /// <summary>
    /// User's email address
    /// </summary>
    [Required]
    public required string Email { get; init; }

    /// <summary>
    /// User's password
    /// </summary>
    [Required]
    public required string Password { get; init; }

    /// <summary>
    /// Password confirmation
    /// </summary>
    [Required]
    public required string ConfirmPassword { get; init; }

    /// <summary>
    /// User's phone number
    /// </summary>
    public string? PhoneNumber { get; init; }

    /// <summary>
    /// Department the user belongs to (string-based)
    /// </summary>
    public string? Department { get; init; }

    /// <summary>
    /// Hotel ID the user is associated with
    /// </summary>
    public Guid? HotelId { get; init; }

    /// <summary>
    /// Role ID to assign to the user
    /// </summary>
    [Required]
    public required Guid RoleId { get; init; }

    /// <summary>
    /// Optional Gender (required when assigning Spa Therapist role)
    /// </summary>
    public Gender? Gender { get; init; }

    /// <summary>
    /// Reason for role assignment (optional)
    /// </summary>
    public string? RoleAssignmentReason { get; init; }
}

/// <summary>
/// Validator for creating user request
/// </summary>
public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    private static readonly Regex PasswordRegex = new(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]",
        RegexOptions.Compiled);

    public CreateUserRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First name is required")
            .MaximumLength(50)
            .WithMessage("First name cannot exceed 50 characters")
            .Matches(@"^[a-zA-Z\s'-]+$")
            .WithMessage("First name can only contain letters, spaces, hyphens, and apostrophes");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Last name is required")
            .MaximumLength(50)
            .WithMessage("Last name cannot exceed 50 characters")
            .Matches(@"^[a-zA-Z\s'-]+$")
            .WithMessage("Last name can only contain letters, spaces, hyphens, and apostrophes");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required")
            .EmailAddress()
            .WithMessage("Invalid email format")
            .MaximumLength(255)
            .WithMessage("Email cannot exceed 255 characters");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required")
            .MinimumLength(8)
            .WithMessage("Password must be at least 8 characters long")
            .MaximumLength(100)
            .WithMessage("Password cannot exceed 100 characters")
            .Must(HaveValidPasswordStrength)
            .WithMessage("Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty()
            .WithMessage("Password confirmation is required")
            .Equal(x => x.Password)
            .WithMessage("Password and confirmation password do not match");

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^\+?[1-9]\d{1,14}$")
            .WithMessage("Invalid phone number format")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

        RuleFor(x => x.Department)
            .MaximumLength(100)
            .WithMessage("Department cannot exceed 100 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Department));

        RuleFor(x => x.RoleId)
            .NotEqual(Guid.Empty)
            .WithMessage("Role ID is required and must be a valid GUID");

        RuleFor(x => x.RoleAssignmentReason)
            .MaximumLength(500)
            .WithMessage("Role assignment reason cannot exceed 500 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.RoleAssignmentReason));

        RuleFor(x => x.HotelId)
            .NotEqual(Guid.Empty)
            .WithMessage("Hotel ID must be a valid GUID")
            .When(x => x.HotelId.HasValue);
    }

    private static bool HaveValidPasswordStrength(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false;

        return password.Any(char.IsUpper) &&
               password.Any(char.IsLower) &&
               password.Any(char.IsDigit) &&
               password.Any(c => "@$!%*?&".Contains(c));
    }
}