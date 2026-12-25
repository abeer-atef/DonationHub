using Domain.Common;
using MediatR;

namespace Application.Features.Campaigns.Commands.CreateCampaign;

public sealed record CreateCampaignCommand(
    string TitleAr, string TitleEn,
    string DescriptionAr, string DescriptionEn,
    decimal GoalAmount, DateTime EndDate, Guid CategoryId,
    Guid CreatedByUserId) : IRequest<Result<CreatedCampaignDto>>;