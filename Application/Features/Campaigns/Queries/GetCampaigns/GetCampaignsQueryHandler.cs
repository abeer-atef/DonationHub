using Application.Interfaces;
using Domain.Common;
using Domain.Enums;
using MediatR;

namespace Application.Features.Campaigns.Queries.GetCampaigns;

public sealed class GetCampaignsQueryHandler
    : IRequestHandler<GetCampaignsQuery, Result<IReadOnlyList<CampaignSummaryDto>>>
{
    private readonly IAppDbContext _db;
    private readonly TimeProvider _time;

    public GetCampaignsQueryHandler(IAppDbContext db, TimeProvider time)
    {
        _db = db; _time = time;
    }

    public async Task<Result<IReadOnlyList<CampaignSummaryDto>>> Handle(
        GetCampaignsQuery request, CancellationToken ct)
    {
        IReadOnlyList<CampaignSummaryDto> list = await CampaignListReader.ReadAsync(
            _db, CampaignStatus.Active, request.Language,
            _time.GetUtcNow().UtcDateTime, ct);

        return Result.Success(list);
    }
}