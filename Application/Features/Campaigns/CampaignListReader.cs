// CampaignListReader.cs
using Application.Interfaces;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Campaigns;

internal static class CampaignListReader
{
    public static async Task<IReadOnlyList<CampaignSummaryDto>> ReadAsync(
        IAppDbContext db, CampaignStatus status, string language,
        DateTime nowUtc, CancellationToken ct)
    {
        var isArabic = language == "ar";

        var rows = await db.Campaigns
            .AsNoTracking()
            .Where(c => c.Status == status)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new
            {
                c.Id,
                Title = isArabic ? c.TitleAr : c.TitleEn,
                Description = isArabic ? c.DescriptionAr : c.DescriptionEn,
                c.GoalAmount, c.RaisedAmount, c.EndDate,
                c.CategoryId, c.BannerFileName, c.Status
            })
            .ToListAsync(ct);

        return rows.Select(r => new CampaignSummaryDto(
            r.Id, r.Title, r.Description,
            r.GoalAmount, r.RaisedAmount,
            CampaignCalculator.ProgressPercent(r.RaisedAmount, r.GoalAmount),
            CampaignCalculator.DaysLeft(r.EndDate, nowUtc),
            r.EndDate, r.CategoryId, r.BannerFileName, r.Status)).ToList();
    }
}