// GetCategoryQueryHandler.cs
using Application.Interfaces;
using Domain.Common;
using Domain.Common.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Categories.Queries.GetCategoryById;

public sealed class GetCategoryByIdQueryHandler
    : IRequestHandler<GetCategoryByIdQuery, Result<CategoryDto>>
{
    private readonly IAppDbContext _db;
    public GetCategoryByIdQueryHandler(IAppDbContext db) => _db = db;

    public async Task<Result<CategoryDto>> Handle(GetCategoryByIdQuery request, CancellationToken ct)
    {
        var catDto = await _db.Categories
            .AsNoTracking()
            .Where(c => c.Id == request.Id)
            .Select(c => new CategoryDto(c.Id, c.NameAr, c.NameEn, c.DescriptionAr, c.DescriptionEn))
            .FirstOrDefaultAsync(ct);

        return catDto is null
            ? Result.Failure<CategoryDto>(CategoryErrors.NotFound)
            : Result.Success(catDto);
    }
}