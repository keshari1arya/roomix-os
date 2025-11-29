using FluentValidation;

namespace RoomixOS.Application.GuestExperience.Request;

public class UpdateSpecialInstructionsRequest
{
    public string? SpecialInstructions { get; set; }
}

public class UpdateSpecialInstructionsRequestValidator : AbstractValidator<UpdateSpecialInstructionsRequest>
{
    public UpdateSpecialInstructionsRequestValidator()
    {
        RuleFor(x => x.SpecialInstructions).MaximumLength(500).When(x => x.SpecialInstructions != null);
    }
}
