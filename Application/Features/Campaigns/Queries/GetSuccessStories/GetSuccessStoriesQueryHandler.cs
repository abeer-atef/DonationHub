// GetCampaigns/GetCampaignsQueryHandler.cs
using Application.Interfaces;
using Domain.Common;
using Domain.Enums;
using MediatR;

namespace Application.Features.Campaigns.Queries.GetSuccessStories;
    
public sealed class GetSuccessStoriesQueryHandler
    : IRequestHandler<GetSuccessStoriesQuery, Result<IReadOnlyList<CampaignSummaryDto>>>
{
    private readonly IAppDbContext _db;
    private readonly TimeProvider _time;

    public GetSuccessStoriesQueryHandler(IAppDbContext db, TimeProvider time)
    {
        _db = db; _time = time;
    }

    public async Task<Result<IReadOnlyList<CampaignSummaryDto>>> Handle(
        GetSuccessStoriesQuery request, CancellationToken ct)
    {
        IReadOnlyList<CampaignSummaryDto> list = await CampaignListReader.ReadAsync(
            _db, CampaignStatus.Completed, request.Language,
            _time.GetUtcNow().UtcDateTime, ct);

        return Result.Success(list);
    }
}