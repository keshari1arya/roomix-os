using FluentValidation;
using RoomixOS.Domain.Common.Enums;

namespace RoomixOS.Application.Auth.Request;

public sealed record UpdateUserRequest
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Department { get; init; }
    public Guid? HotelId { get; init; }
    public Gender? Gender { get; init; }
    public bool IsActive { get; init; } = true;

    /// <summary>
    /// New role ID to assign to the user (optional - only if role is being changed)
    /// </summary>
    public Guid? NewRoleId { get; init; }

    /// <summary>
    /// Reason for role change (optional)
    /// </summary>
    public string? RoleChangeReason { get; init; }
}

public sealed class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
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

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^\+?[1-9]\d{1,14}$")
            .WithMessage("Invalid phone number format")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

        RuleFor(x => x.Department)
            .MaximumLength(100)
            .WithMessage("Department cannot exceed 100 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Department));

        RuleFor(x => x.NewRoleId)
            .NotEqual(Guid.Empty)
            .WithMessage("New role ID must be a valid GUID")
            .When(x => x.NewRoleId.HasValue);

        RuleFor(x => x.RoleChangeReason)
            .MaximumLength(500)
            .WithMessage("Role change reason cannot exceed 500 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.RoleChangeReason));
    }
}
