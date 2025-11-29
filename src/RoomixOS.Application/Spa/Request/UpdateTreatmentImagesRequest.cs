using FluentValidation;

namespace RoomixOS.Application.Spa.Request;

public sealed record UpdateTreatmentImagesRequest
{
    public Guid? PrimaryImageAssetId { get; init; }
    public IReadOnlyList<Guid> ImageAssetIds { get; init; } = Array.Empty<Guid>();
}

public sealed class UpdateTreatmentImagesRequestValidator : AbstractValidator<UpdateTreatmentImagesRequest>
{
    public UpdateTreatmentImagesRequestValidator()
    {
        RuleFor(x => x.ImageAssetIds)
            .NotNull();

        RuleFor(x => x.PrimaryImageAssetId)
            .Must((request, primaryId) => !primaryId.HasValue || request.ImageAssetIds.Contains(primaryId.Value))
            .When(x => x.PrimaryImageAssetId.HasValue)
            .WithMessage("Primary image asset ID must be included in the image asset IDs list");
    }
}


