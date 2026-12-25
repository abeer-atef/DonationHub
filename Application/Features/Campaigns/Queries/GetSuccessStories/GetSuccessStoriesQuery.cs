using Domain.Common;
using MediatR;

namespace Application.Features.Campaigns.Queries.GetSuccessStories;

public sealed record GetSuccessStoriesQuery(string Language):IRequest<Result<IReadOnlyList<CampaignSummaryDto>>>;