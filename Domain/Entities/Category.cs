using Domain.Exceptions;

namespace Domain.Entities;

public class Category
{
    public Guid Id { get; private set; }
    public string NameAr { get; private set; } = default!;
    public string NameEn { get; private set; } = default!;
    public string DescriptionAr { get; private set; } = default!;
    public string DescriptionEn { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Category() { }

    public static Category Create(string nameAr, string nameEn, string descriptionAr, string descriptionEn) => new()
    {
        Id = Guid.NewGuid(),
        NameAr = nameAr,
        NameEn = nameEn,
        DescriptionAr = descriptionAr,
        DescriptionEn = descriptionEn,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    public void Update(string nameAr, string nameEn, string descriptionAr, string descriptionEn, DateTime updatedAt)
    {
        NameAr = nameAr;
        NameEn = nameEn;
        DescriptionAr = descriptionAr;
        DescriptionEn = descriptionEn;
        UpdatedAt = updatedAt;
    }

    public void _EnsureCanBeDeleted(bool hasCampaigns)
    {
        if (hasCampaigns)
        {
            throw new DomainException("Category.HasAssociatedCampaigns", "Cannot delete category with associated campaigns.");
        }
    }
}