using Domain.Common;
using MediatR;

namespace Application.Features.Campaigns.Commands.DeleteCampaign;

public sealed record DeleteCampaignCommand(Guid Id) : IRequest<Result>;