using Domain.Enums;
namespace Application.Features.Campaigns;

public sealed record CampaignSummaryDto(
    Guid Id, string Title, string Description,
    decimal GoalAmount, decimal RaisedAmount,
    decimal ProgressPercent, int DaysLeft,
    DateTime EndDate, Guid CategoryId,
    string? BannerFileName, CampaignStatus Status);