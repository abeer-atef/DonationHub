using Application.Features.Campaigns.Commands.CreateCampaign;
using FluentAssertions;

namespace UnitTests.Application;

public class CreateCampaignCommandValidatorTests
{
    private readonly CreateCampaignCommandValidator _validator = new();

    private static CreateCampaignCommand Valid() => new(
        "عنوان", "Title", "وصف", "Desc", 100m,
        DateTime.UtcNow.AddDays(5), Guid.NewGuid(), Guid.NewGuid());

    [Fact]
    public void Validate_ValidCommand_Passes()
    {
        _validator.Validate(Valid()).IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_MissingTitles_Fails()
    {
        var cmd = Valid() with { TitleAr = "", TitleEn = "" };

        var result = _validator.Validate(cmd);

        result.Errors.Select(e => e.PropertyName)
            .Should().Contain(["TitleAr", "TitleEn"]);
    }

    [Fact]
    public void Validate_GoalZero_Fails()
    {
        var result = _validator.Validate(Valid() with { GoalAmount = 0m });

        result.Errors.Should().Contain(e => e.PropertyName == "GoalAmount");
    }

    [Fact]
    public void Validate_EmptyCategoryId_Fails()
    {
        var result = _validator.Validate(Valid() with { CategoryId = Guid.Empty });

        result.Errors.Should().Contain(e => e.PropertyName == "CategoryId");
    }
}