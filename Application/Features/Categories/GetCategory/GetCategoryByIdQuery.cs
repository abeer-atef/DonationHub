using Domain.Common;
using MediatR;

namespace Application.Features.Categories.GetCategory;

public sealed record GetCategoryByIdQuery(Guid Id) : IRequest<Result<CategoryDto>>;