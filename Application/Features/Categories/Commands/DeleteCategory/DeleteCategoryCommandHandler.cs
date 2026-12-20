using Application.Interfaces;
using Domain.Common;
using Domain.Common.Errors;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Categories.Commands.DeleteCategory;

public sealed class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Result>
{
    private readonly IAppDbContext _db;
    private readonly IGenericRepository<Category> _repo;
    private readonly IUnitOfWork _uow;

    public DeleteCategoryCommandHandler(IAppDbContext db, IGenericRepository<Category> repo, IUnitOfWork uow)
    {
        _db = db; _repo = repo; _uow = uow;
    }

    public async Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _repo.GetByIdAsync(request.Id, cancellationToken);
        if (category is null) return Result.Failure(CategoryErrors.NotFound);


        var hasCampaigns = await _db.Campaigns.IgnoreQueryFilters().AnyAsync(x => x.CategoryId == request.Id, cancellationToken);
        var canBeDeleted = category.CanBeDeleted(hasCampaigns);

        if (canBeDeleted.IsFailure) return Result.Failure(CategoryErrors.HasCampaigns);

        _repo.Delete(category);
        await _uow.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}