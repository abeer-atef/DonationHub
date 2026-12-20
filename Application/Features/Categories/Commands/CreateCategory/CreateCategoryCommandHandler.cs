using Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using MediatR;
using Domain.Common;
using Domain.Common.Errors;

namespace Application.Features.Categories.Commands.CreateCategory;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Result<CategoryDto>>
{
     private readonly IAppDbContext _db;
    private readonly IGenericRepository<Category> _repo;
    private readonly IUnitOfWork _uow;
    private readonly TimeProvider _time;

    public CreateCategoryCommandHandler(IAppDbContext db, IGenericRepository<Category> repo,
        IUnitOfWork uow, TimeProvider time)
    {
        _db = db; _repo = repo; _uow = uow; _time = time;
    }

    public async Task<Result<CategoryDto>> Handle(CreateCategoryCommand request, CancellationToken ct)
    {
        var exists = await _db.Categories
            .AnyAsync(c => c.NameAr == request.NameAr || c.NameEn == request.NameEn, ct);

        if (exists)
            return Result.Failure<CategoryDto>(CategoryErrors.DuplicateName);
            
        var category = Category.Create(request.NameAr, request.NameEn, _time.GetUtcNow().UtcDateTime, request.DescriptionAr, request.DescriptionEn);
        await _repo.AddAsync(category);
        await _uow.SaveChangesAsync();

        return Result.Success(new CategoryDto(category.Id, category.NameAr, category.NameEn, category.DescriptionAr, category.DescriptionEn));
    }

}