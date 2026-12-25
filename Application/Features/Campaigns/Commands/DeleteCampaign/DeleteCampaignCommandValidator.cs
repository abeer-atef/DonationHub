using FluentValidation;

namespace Application.Features.Campaigns.Commands.DeleteCampaign;

public sealed class DeleteCampaignCommandValidator : AbstractValidator<DeleteCampaignCommand>
{
    public DeleteCampaignCommandValidator() => RuleFor(x => x.Id).NotEmpty();
}