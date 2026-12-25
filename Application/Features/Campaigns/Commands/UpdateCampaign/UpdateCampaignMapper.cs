using Domain.Entities;

namespace Application.Features.Campaigns.Commands.UpdateCampaign;

internal static class UpdateCampaignMapper
{
    public static UpdatedCampaignDto ToCampaignAdminDto(Campaign c, DateTime nowUtc) => new(
        c.Id, c.TitleAr, c.TitleEn, c.DescriptionAr, c.DescriptionEn,
        c.GoalAmount, c.RaisedAmount,
        CampaignCalculator.ProgressPercent(c.RaisedAmount, c.GoalAmount),
        CampaignCalculator.DaysLeft(c.EndDate, nowUtc),
        c.EndDate, c.CategoryId, c.BannerFileName, c.Status,
        c.CreatedAt, c.UpdatedAt,
        Convert.ToBase64String(c.RowVersion));
}