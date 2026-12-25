using Domain.Common;
using MediatR;

namespace Application.Features.Campaigns.Commands.UpdateCampaign;

public sealed record UpdateCampaignCommand(
    Guid Id,
    string TitleAr, string TitleEn,
    string DescriptionAr, string DescriptionEn,
    decimal GoalAmount, DateTime EndDate, Guid CategoryId,
    string RowVersion) : IRequest<Result<UpdatedCampaignDto>>;