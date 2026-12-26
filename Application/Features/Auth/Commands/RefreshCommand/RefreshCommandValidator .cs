using FluentValidation;

namespace Application.Features.Auth.Commands.RefreshCommand;
public sealed class RefreshCommandValidator : AbstractValidator<RefreshCommand>
{
    public RefreshCommandValidator() => RuleFor(x => x.RefreshToken).NotEmpty();
}