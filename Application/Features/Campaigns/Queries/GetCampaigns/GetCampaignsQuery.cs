using Domain.Common;
using MediatR;

namespace Application.Features.Campaigns.Queries.GetCampaigns;

public sealed record GetCampaignsQuery(string Language):IRequest<Result<IReadOnlyList<CampaignSummaryDto>>>;