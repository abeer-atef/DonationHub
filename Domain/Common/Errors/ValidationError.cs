
namespace Domain.Common.Errors;

public class ValidationError
{
    public static Error Failed=new("Validation.Failed","One or more validation errors occurred.",ErrorType.Validation);
}