using Domain.Constants;
using FluentValidation;

namespace Application.Features.Auth.Commands.CreateStaffCommand;
public sealed class CreateStaffCommandValidator : AbstractValidator<CreateStaffCommand>
{
    public CreateStaffCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TemporaryPassword).NotEmpty();
        RuleFor(x => x.Role).Must(r => r is Roles.Admin or Roles.CampaignManager)
            .WithMessage("Role must be Admin or CampaignManager.");
    }
}