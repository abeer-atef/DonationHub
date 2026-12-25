using Domain.Enums;
namespace Application.Features.Campaigns.Commands.UpdateCampaign;
public sealed record UpdatedCampaignDto(
    Guid Id,
    string TitleAr, string TitleEn,
    string DescriptionAr, string DescriptionEn,
    decimal GoalAmount, decimal RaisedAmount,
    decimal ProgressPercent, int DaysLeft,
    DateTime EndDate, Guid CategoryId,
    string? BannerFileName, CampaignStatus Status,
    DateTime CreatedAt, DateTime UpdatedAt,
    string RowVersion);