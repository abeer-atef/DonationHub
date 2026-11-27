namespace Application.Features.Auth;

//internal result returned by ITokenService
//caries only the access token and its expiration date
//it used between JWTTokenService (Infrastructure) and AuthService (Application)
//it is never sent to the client
public record AccessTokenResult(string AccessToken, DateTime ExpiresAtUtc);