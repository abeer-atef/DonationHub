// CategoryDto.cs  (Output)
namespace Application.Features.Categories;

public record CategoryDto(
    Guid Id, string NameAr, string NameEn,
    string? DescriptionAr, string? DescriptionEn);