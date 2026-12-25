using Domain.Common.Errors;
using Domain.Entities;
using Domain.Enums;
using FluentAssertions;

namespace UnitTests.Domain;

public class CampaignTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

    private static Campaign NewCampaign(decimal goal = 1000m, DateTime? end = null)
        => Campaign.Create("عنوان", "Title", "وصف", "Desc",
            goal, end ?? Now.AddDays(10), Guid.NewGuid(), Guid.NewGuid(), Now).Value();

    [Fact]
    public void Create_GoalZero_ReturnsValidationFailure()
    {
        var result = Campaign.Create("a", "b", "c", "d", 0m, Now.AddDays(1),
            Guid.NewGuid(), Guid.NewGuid(), Now);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ValidationError.Failed);
    }

    [Fact]
    public void Create_EndDateInPast_ReturnsEndDateInPast()
    {
        var result = Campaign.Create("a", "b", "c", "d", 100m, Now.AddDays(-1),
            Guid.NewGuid(), Guid.NewGuid(), Now);

        result.Error.Should().Be(CampaignErrors.EndDateInPast);
    }

    [Fact]
    public void Create_Valid_StartsActiveWithZeroRaised()
    {
        var campaign = NewCampaign();

        campaign.Status.Should().Be(CampaignStatus.Active);
        campaign.RaisedAmount.Should().Be(0m);
    }

    [Fact]
    public void Update_GoalBelowRaised_ReturnsGoalBelowRaised()
    {
        var campaign = NewCampaign(goal: 1000m);
        campaign.AddSuccessfulDonation(500m, Now);

        var result = campaign.Update("a", "b", "c", "d",
            campaign.CategoryId, Now.AddDays(5), 400m, Now);

        result.Error.Should().Be(CampaignErrors.GoalBelowRaised);
    }

    [Fact]
    public void Update_EndDateInPast_ReturnsEndDateInPast()
    {
        var campaign = NewCampaign();

        var result = campaign.Update("a", "b", "c", "d",
            campaign.CategoryId, Now.AddDays(-1), 1000m, Now);

        result.Error.Should().Be(CampaignErrors.EndDateInPast);
    }

    [Fact]
    public void Update_CompletedCampaign_ReturnsNotActive()
    {
        var campaign = NewCampaign(goal: 100m);
        campaign.AddSuccessfulDonation(100m, Now);     

        var result = campaign.Update("a", "b", "c", "d",
            campaign.CategoryId, Now.AddDays(5), 500m, Now);

        result.Error.Should().Be(CampaignErrors.NotActive);
    }

    [Fact]
    public void AddSuccessfulDonation_ReachingGoal_MarksCompleted()
    {
        var campaign = NewCampaign(goal: 100m);

        var result = campaign.AddSuccessfulDonation(100m, Now);

        result.IsSuccess.Should().BeTrue();
        campaign.Status.Should().Be(CampaignStatus.Completed);
    }

    [Fact]
    public void AddSuccessfulDonation_BelowGoal_StaysActive()
    {
        var campaign = NewCampaign(goal: 100m);

        campaign.AddSuccessfulDonation(40m, Now);

        campaign.Status.Should().Be(CampaignStatus.Active);
        campaign.RaisedAmount.Should().Be(40m);
    }

    [Fact]
    public void CanAcceptDonation_AfterEndDate_ReturnsFalse()
    {
        var campaign = NewCampaign(end: Now.AddDays(1));

        campaign.CanAcceptDonation(Now.AddDays(2)).Should().BeFalse();
    }
}