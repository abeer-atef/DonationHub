namespace Application.Features.Campaigns;

public static class CampaignCalculator
{
    public static decimal ProgressPercent(decimal raised, decimal goal)
    {
        if (goal <= 0) return 0;
        return Math.Min(100m, Math.Round(raised / goal * 100m, 2));
    }

    public static int DaysLeft(DateTime endDateUtc, DateTime nowUtc)
        => Math.Max(0, (int)Math.Ceiling((endDateUtc - nowUtc).TotalDays));
}