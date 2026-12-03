using Project1.DTOs;

namespace Project1.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<AuthResponseDto> RefreshTokenAsync(string refreshToken, string? accessToken = null);
        Task<bool> RevokeTokenAsync(string refreshToken, string? accessToken = null);
    }
}
