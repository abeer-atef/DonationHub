using Application.Features.Campaigns;
using FluentAssertions;

namespace UnitTests.Application;

public class CampaignCalculatorsTests
{
    [Fact]
    public void ProgressPercent_RaisedAboveGoal_IsCappedAt100()
    {
        CampaignCalculator.ProgressPercent(raised: 1500m, goal: 1000m).Should().Be(100m);
    }

    [Fact]
    public void ProgressPercent_HalfRaised_Is50()
    {
        CampaignCalculator.ProgressPercent(500m, 1000m).Should().Be(50m);
    }

    [Fact]
    public void DaysLeft_FutureEndDate_ReturnsRemainingDays()
    {
        var now = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

        CampaignCalculator.DaysLeft(now.AddDays(10), now).Should().Be(10);
    }

    [Fact]
    public void DaysLeft_EndDateInPast_IsNeverNegative()
    {
        var now = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

        CampaignCalculator.DaysLeft(now.AddDays(-5), now).Should().Be(0);
    }
}