// CreateCategoryRequest.cs  (Input)
using System.ComponentModel.DataAnnotations;
namespace Application.Features.Categories.Commands.CreateCategory;

public class CreateCategoryRequest
{
    [MaxLength(100)] public string NameAr { get; set; } = string.Empty;
    [MaxLength(100)] public string NameEn { get; set; } = string.Empty;
    [MaxLength(500)] public string? DescriptionAr { get; set; }
    [MaxLength(500)] public string? DescriptionEn { get; set; }
}