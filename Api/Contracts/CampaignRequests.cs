namespace Api.Contracts;

public sealed record CreateCampaignRequest(
    string TitleAr, string TitleEn,
    string DescriptionAr, string DescriptionEn,
    decimal GoalAmount, DateTime EndDate, Guid CategoryId);

public sealed record UpdateCampaignRequest(
    string TitleAr, string TitleEn,
    string DescriptionAr, string DescriptionEn,
    decimal GoalAmount, DateTime EndDate, Guid CategoryId,
    string RowVersion);