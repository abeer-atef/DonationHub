using Application.Interfaces;
using Domain.Common;
using Domain.Common.Errors;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Categories.Commands.UpdateCategory;

public sealed class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Result<CategoryDto>>
{  
    private readonly IAppDbContext _db;
    private readonly IGenericRepository<Category> _repo;
    private readonly IUnitOfWork _uow;
    private readonly TimeProvider _time;

    public UpdateCategoryCommandHandler(IAppDbContext db, IGenericRepository<Category> repo,
        IUnitOfWork uow, TimeProvider time)
    {
        _db = db; _repo = repo; _uow = uow; _time = time;
    }

  public async Task<Result<CategoryDto>> Handle(UpdateCategoryCommand r, CancellationToken ct)
    {
        var category = await _repo.GetByIdAsync(r.Id, ct);
        if (category is null)
            return Result.Failure<CategoryDto>(CategoryErrors.NotFound);

        var duplicate = await _db.Categories
            .AnyAsync(c => (c.NameAr == r.NameAr || c.NameEn == r.NameEn) && c.Id != r.Id, ct);
        if (duplicate)
            return Result.Failure<CategoryDto>(CategoryErrors.DuplicateName);

        category.Update(r.NameAr, r.NameEn, r.DescriptionAr, r.DescriptionEn,
            _time.GetUtcNow().UtcDateTime);
        await _uow.SaveChangesAsync(ct);

        return Result.Success(new CategoryDto(category.Id, category.NameAr, category.NameEn,
            category.DescriptionAr, category.DescriptionEn));
    }

}