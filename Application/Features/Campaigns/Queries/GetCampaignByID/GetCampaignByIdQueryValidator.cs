using Application.Features.Campaigns.Queries.GetCampaignByID;
using FluentValidation;

public sealed class GetCampaignQueryValidator : AbstractValidator<GetCampaignQuery>
{
    public GetCampaignQueryValidator() => RuleFor(x => x.Id).NotEmpty();
}