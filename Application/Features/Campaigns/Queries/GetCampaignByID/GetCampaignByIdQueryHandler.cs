using Application.Interfaces;
using Domain.Common;
using Domain.Common.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Campaigns.Queries.GetCampaignByID;

public sealed class GetCampaignQueryHandler
    : IRequestHandler<GetCampaignQuery, Result<CampaignDetailDto>>
{
    private readonly IAppDbContext _db;
    private readonly TimeProvider _time;

    public GetCampaignQueryHandler(IAppDbContext db, TimeProvider time)
    {
        _db = db; _time = time;
    }

    public async Task<Result<CampaignDetailDto>> Handle(GetCampaignQuery request, CancellationToken ct)
    {
        var isArabic = request.Language == "ar";

        var c = await _db.Campaigns
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new
            {
                x.Id,
                Title = isArabic ? x.TitleAr : x.TitleEn,
                Description = isArabic ? x.DescriptionAr : x.DescriptionEn,
                x.GoalAmount, x.RaisedAmount, x.EndDate, x.CategoryId,
                x.BannerFileName, x.Status, x.CreatedAt, x.UpdatedAt, x.RowVersion
            })
            .FirstOrDefaultAsync(ct);

        if (c is null)
            return Result.Failure<CampaignDetailDto>(CampaignErrors.NotFound);

        var now = _time.GetUtcNow().UtcDateTime;

        return Result.Success(new CampaignDetailDto(
            c.Id, c.Title, c.Description,
            c.GoalAmount, c.RaisedAmount,
            CampaignCalculator.ProgressPercent(c.RaisedAmount, c.GoalAmount),
            CampaignCalculator.DaysLeft(c.EndDate, now),
            c.EndDate, c.CategoryId, c.BannerFileName, c.Status,
            c.CreatedAt, c.UpdatedAt,
            Convert.ToBase64String(c.RowVersion)));
    }
}