using Domain.Common;
using MediatR;

namespace Application.Features.Categories.GetCategories;

public sealed record GetCategoriesQuery : IRequest<Result<IReadOnlyList<CategoryDto>>>;