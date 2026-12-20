// UpdateCategoryRequest.cs  (Input)
using System.ComponentModel.DataAnnotations;
namespace Application.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryRequest
{
    [MaxLength(100)] public string NameAr { get; set; } = string.Empty;
    [MaxLength(100)] public string NameEn { get; set; } = string.Empty;
    [MaxLength(500)] public string? DescriptionAr { get; set; }
    [MaxLength(500)] public string? DescriptionEn { get; set; }
}