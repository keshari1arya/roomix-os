using System.ComponentModel.DataAnnotations;
using FluentValidation;

namespace RoomixOS.Application.Assets.Request;

/// <summary>
/// Request DTO for promoting a temporary asset to permanent storage
/// </summary>
public class PromoteAssetRequest
{
    /// <summary>
    /// ID of the entity to associate the promoted asset with
    /// </summary>
    public Guid EntityId { get; set; }
}

/// <summary>
/// Validator for PromoteAssetRequest
/// </summary>
public class PromoteAssetRequestValidator : AbstractValidator<PromoteAssetRequest>
{
    public PromoteAssetRequestValidator()
    {
        RuleFor(x => x.EntityId)
            .NotEmpty()
            .WithMessage("EntityId is required");
    }
}