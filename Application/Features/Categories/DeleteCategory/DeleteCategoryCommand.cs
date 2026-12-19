using Domain.Common;
using MediatR;

namespace Application.Features.Categories.DeleteCategory;  

public sealed record DeleteCategoryCommand(Guid Id) : IRequest<Result>;