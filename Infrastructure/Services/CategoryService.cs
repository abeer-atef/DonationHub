using Application.Features.Categories;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;
    private readonly IGenericRepository<Category> _repo;
    private readonly IUnitOfWork _uow;
    private readonly TimeProvider _time;

    public CategoryService(AppDbContext db, IGenericRepository<Category> repo,
        IUnitOfWork uow, TimeProvider time)
    {
        _db = db; _repo = repo; _uow = uow; _time = time;
    }

    private DateTime Now() => _time.GetUtcNow().UtcDateTime;

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct)
        => await _db.Categories.AsNoTracking()
            .OrderBy(c => c.NameEn)
            .Select(c => new CategoryDto(c.Id, c.NameAr, c.NameEn, c.DescriptionAr, c.DescriptionEn))
            .ToListAsync();

    public async Task<CategoryDto> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var dto = await _db.Categories.AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryDto(c.Id, c.NameAr, c.NameEn, c.DescriptionAr, c.DescriptionEn))
            .FirstOrDefaultAsync();

        return dto ?? throw NotFound();
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest r, CancellationToken ct)
    {
        await EnsureNamesUniqueAsync(r.NameAr, r.NameEn, null);

        var category = Category.Create(r.NameAr, r.NameEn, Now(), r.DescriptionAr, r.DescriptionEn);
        await _repo.AddAsync(category);
        await _uow.SaveChangesAsync();

        return ToDto(category);
    }

    public async Task<CategoryDto> UpdateAsync(Guid id, UpdateCategoryRequest r, CancellationToken ct)
    {
        var category = await _repo.GetByIdAsync(id) ?? throw NotFound();
        await EnsureNamesUniqueAsync(r.NameAr, r.NameEn, id);

        category.Update(r.NameAr, r.NameEn, r.DescriptionAr, r.DescriptionEn, Now());
        await _uow.SaveChangesAsync();

        return ToDto(category);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var category = await _repo.GetByIdAsync(id) ?? throw NotFound();

        var hasCampaigns = await _db.Campaigns.IgnoreQueryFilters().AnyAsync(c => c.CategoryId == id);
        if (hasCampaigns)
            throw new DomainException("Category.HasCampaigns",
                "Category has campaigns and cannot be deleted.");

        var canBeDeleted = category.CanBeDeleted(hasCampaigns);
        if (!canBeDeleted.IsSuccess)
            throw new DomainException(canBeDeleted.Error.Code, canBeDeleted.Error.Message);

        _repo.Delete(category);
        await _uow.SaveChangesAsync();
    }

    private async Task EnsureNamesUniqueAsync(string nameAr, string nameEn, Guid? excludeId)
    {
        var duplicate = await _db.Categories.AnyAsync(c =>
            (c.NameAr == nameAr || c.NameEn == nameEn) && c.Id != excludeId);

        if (duplicate)
            throw new DomainException("Category.DuplicateName",
                "A category with the same Arabic or English name already exists.");
    }

    private static DomainException NotFound()
        => new("Category.NotFound", "Category not found.");

    private static CategoryDto ToDto(Category c)
        => new(c.Id, c.NameAr, c.NameEn, c.DescriptionAr, c.DescriptionEn);
}