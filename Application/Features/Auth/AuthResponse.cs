namespace Application.Features.Auth
{

    /// <summary>
    /// PUBLIC API response returned to the client by login and refresh.
    /// Combines the access token and the refresh token, and is serialized to JSON.
    /// Built by AuthService from an <see cref="AccessTokenResult"/> plus a new refresh token.
    /// </summary>
    public record AuthResponse(string AccessToken, string RefreshToken,
     DateTime AccessTokenExpiresAtUtc);

}