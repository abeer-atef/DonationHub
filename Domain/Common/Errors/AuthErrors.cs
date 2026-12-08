using Domain.Common;

namespace Domain.Common.Errors;

public class AuthErrors
{
    public static Error InvalidCredentials=new("Auth.InvalidCredentials", "Invalid email or password.",ErrorType.Unauthorized);
    public static Error EmailAlreadyExists=new("Auth.EmailAlreadyExists", "Email already exists.",ErrorType.Conflict);
    public static Error RefreshTokenInvalid=new("Auth.RefreshTokenInvalid", "Refresh token is invalid.",ErrorType.Unauthorized);
    public static Error AccountDeactivated=new("Auth.AccountDeactivated", "Account is deactivated.",ErrorType.Forbidden);

}