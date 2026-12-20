using Domain.Common;
using MediatR;

namespace Application.Features.Categories.Commands.CreateCategory;

public sealed record CreateCategoryCommand(string NameAr, string NameEn, string? DescriptionAr, string? DescriptionEn) : IRequest<Result<CategoryDto>>;