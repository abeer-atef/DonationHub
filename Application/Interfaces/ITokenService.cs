using Application.Features.Auth;

namespace Application.Interfaces
{
    public interface ITokenService
    {
        AccessTokenResult CreateAccessToken(Guid userId, string email,
         IEnumerable<string> roles, DateTime nowUtc);

        string GenerateRefreshToken();

        string Hash(string token);
    }
}