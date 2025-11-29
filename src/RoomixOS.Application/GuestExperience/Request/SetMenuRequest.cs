using FluentValidation;

namespace RoomixOS.Application.GuestExperience.Request;

public class SetMenuRequest
{
    public Guid? MenuId { get; set; }
}

public class SetMenuRequestValidator : AbstractValidator<SetMenuRequest>
{
    public SetMenuRequestValidator()
    {
        RuleFor(x => x.MenuId).NotEmpty().When(x => x.MenuId != null);
    }
}
