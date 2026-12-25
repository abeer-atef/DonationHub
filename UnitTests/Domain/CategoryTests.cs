using Domain.Common.Errors;
using Domain.Entities;
using FluentAssertions;

namespace UnitTests.Domain;

public class CategoryTests
{
    private static Category NewCategory()
        => Category.Create("صحة", "Health",DateTime.UnixEpoch, null, null );

    [Fact]
    public void CanBeDeleted_WithCampaigns_ReturnsHasCampaigns()
    {
        var result = NewCategory().CanBeDeleted(hasCampaigns: true);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(CategoryErrors.HasCampaigns);
    }

    [Fact]
    public void CanBeDeleted_WithoutCampaigns_Succeeds()
    {
        NewCategory().CanBeDeleted(hasCampaigns: false).IsSuccess.Should().BeTrue();
    }
}