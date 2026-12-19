using Domain.Common;
using MediatR;

namespace Application.Features.Categories.UpdateCategory;

public sealed record UpdateCategoryCommand(Guid Id, string NameAr, string NameEn, string? DescriptionAr, string? DescriptionEn) : IRequest<Result<CategoryDto>>;