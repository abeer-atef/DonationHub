using Application.Behaviors;
using Domain.Common;
using Domain.Common.Errors;
using FluentAssertions;
using FluentValidation;
using MediatR;
using Moq;

namespace UnitTests.Application;

public class ValidationBehaviorTests
{
    public sealed record TestCommand(string Name) : IRequest<Result<string>>;

    private sealed class TestValidator : AbstractValidator<TestCommand>
    {
        public TestValidator() => RuleFor(x => x.Name).NotEmpty();
    }

    [Fact]
    public async Task Handle_InvalidRequest_ReturnsValidationFailedAndNeverCallsNext()
    {
        var behavior = new ValidationBehavior<TestCommand, Result<string>>([new TestValidator()]);
        var next = new Mock<RequestHandlerDelegate<Result<string>>>();

        var result = await behavior.Handle(new TestCommand(""), next.Object, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(ValidationError.Failed);
        result.ValidationErrors.Should().ContainKey("Name");
        next.Verify(n => n(), Times.Never);
    }

    [Fact]
    public async Task Handle_ValidRequest_CallsNext()
    {
        var behavior = new ValidationBehavior<TestCommand, Result<string>>([new TestValidator()]);
        var next = new Mock<RequestHandlerDelegate<Result<string>>>();
        next.Setup(n => n()).ReturnsAsync(Result.Success("ok"));

        var result = await behavior.Handle(new TestCommand("x"), next.Object, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        next.Verify(n => n(), Times.Once);
    }
}