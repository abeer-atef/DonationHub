using Domain.Enums;
namespace Application.Features.Campaigns.Commands.CreateCampaign;

public sealed record CreatedCampaignDto(
    Guid Id,
    string TitleAr, string TitleEn,
    string DescriptionAr, string DescriptionEn,
    decimal GoalAmount, decimal RaisedAmount,
    decimal ProgressPercent, int DaysLeft,
    DateTime EndDate, Guid CategoryId,
    string? BannerFileName, CampaignStatus Status,
    DateTime CreatedAt, DateTime UpdatedAt,
    string RowVersion);