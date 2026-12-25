using Domain.Common;
using MediatR;

namespace Application.Features.Campaigns.Queries.GetCampaignByID;


public sealed record GetCampaignQuery(Guid Id, string Language)
    : IRequest<Result<CampaignDetailDto>>;