namespace Application.Features.Auth;

public interface IAuthService
{
    Task<UserProfileDto> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RefreshAsync(string refreshToken);
    Task LogoutAsync(Guid userId, string refreshToken);
    Task<UserProfileDto> GetProfileAsync(Guid userId);
    Task<UserProfileDto> CreateStaffAsync(CreateStaffRequest request);
}