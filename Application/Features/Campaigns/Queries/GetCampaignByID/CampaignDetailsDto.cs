using Domain.Enums;
namespace Application.Features.Campaigns.Queries.GetCampaignByID;

// Public: single campaign (GET by id) 
public sealed record CampaignDetailDto(
    Guid Id, string Title, string Description,
    decimal GoalAmount, decimal RaisedAmount,
    decimal ProgressPercent, int DaysLeft,
    DateTime EndDate, Guid CategoryId,
    string? BannerFileName, CampaignStatus Status,
    DateTime CreatedAt, DateTime UpdatedAt,
    string RowVersion);