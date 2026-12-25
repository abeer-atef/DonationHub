using Application.Features.Campaigns.Commands.CreateCampaign;
using Application.Interfaces;
using Domain.Common.Errors;
using Domain.Entities;
using FluentAssertions;
using Moq;
using UnitTests.TestSupport;

namespace UnitTests.Application;

public class CreateCampaignCommandHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

    private readonly Mock<IAppDbContext> _db = new();
    private readonly Mock<IGenericRepository<Campaign>> _repo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<TimeProvider> _time = new();

    public CreateCampaignCommandHandlerTests() => _time.Setup(t => t.GetUtcNow()).Returns(Now);

    private CreateCampaignCommandHandler Handler()
        => new(_db.Object, _repo.Object, _uow.Object, _time.Object);

    private static CreateCampaignCommand Command(Guid categoryId) => new(
        "عنوان", "Title", "وصف", "Desc", 1000m,
        Now.UtcDateTime.AddDays(10), categoryId, Guid.NewGuid());

    [Fact]
    public async Task Handle_UnknownCategory_ReturnsNotFoundAndNeverSaves()
    {
        _db.Setup(d => d.Categories).Returns(AsyncQueryable.From(Array.Empty<Category>()));

        var result = await Handler().Handle(Command(Guid.NewGuid()), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(CategoryErrors.NotFound);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ValidCommand_AddsCampaignAndSavesOnce()
    {
        var category = Category.Create("صحة", "Health", Now.UtcDateTime, null, null);
        _db.Setup(d => d.Categories).Returns(AsyncQueryable.From([category]));

        var result = await Handler().Handle(Command(category.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        _repo.Verify(r => r.AddAsync(It.IsAny<Campaign>(), It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}