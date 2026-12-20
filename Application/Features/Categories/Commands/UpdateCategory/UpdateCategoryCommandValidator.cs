using FluentValidation;

namespace Application.Features.Categories.Commands.UpdateCategory;


public sealed class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.NameAr)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.NameEn)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.DescriptionAr)
            .MaximumLength(500);

        RuleFor(x => x.DescriptionEn)
            .MaximumLength(500);
    }
}