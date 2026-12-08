namespace Domain.Common.Errors;

public class CategoryErrors
{
    public static Error NotFound = new("Category.NotFound", "Category not found.", ErrorType.NotFound);
    public static Error HasCampaigns  = new("Category.HasCampaigns ", "Category has associated campaigns and cannot be deleted.", ErrorType.Conflict);
    
}