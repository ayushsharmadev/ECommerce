using ECommerce.Application.DTOs.Authentication;

namespace ECommerce.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(
        RegisterDto dto);

    Task<AuthResponseDto?> LoginAsync(
        LoginDto dto);

    Task<AuthResponseDto?> RefreshTokenAsync(
    string refreshToken);
}