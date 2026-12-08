using Domain.Common;
using Domain.Common.Errors;
using Domain.Exceptions;

namespace Domain.Entities;

public class Category
{
    public Guid Id { get; private set; }
    public string NameAr { get; private set; } = default!;
    public string NameEn { get; private set; } = default!;
    public string? DescriptionAr { get; private set; } 
    public string? DescriptionEn { get; private set; } 
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Category() { }

    public static Category Create(string nameAr, string nameEn, DateTime nowUtc, string? descriptionAr, string? descriptionEn) => new()
    {
        Id = Guid.NewGuid(),
        NameAr = nameAr,
        NameEn = nameEn,
        DescriptionAr = descriptionAr,
        DescriptionEn = descriptionEn,
        CreatedAt = nowUtc,
        UpdatedAt = nowUtc
    };

    public void Update(string nameAr, string nameEn, string? descriptionAr, string? descriptionEn, DateTime updatedAt)
    {
        NameAr = nameAr;
        NameEn = nameEn;
        DescriptionAr = descriptionAr;
        DescriptionEn = descriptionEn;
        UpdatedAt = updatedAt;
    }

    public Result CanBeDeleted(bool hasCampaigns)
    {
        return hasCampaigns
            ? Result.Failure(CategoryErrors.HasCampaigns)
            : Result.Success();
    }
}