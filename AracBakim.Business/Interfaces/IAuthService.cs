using AracBakim.Entities.DTOs;

namespace AracBakim.Business.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto> LogoutAsync();
        Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
    }
}
