using ECommerce.Application.DTOs.Authentication;
using ECommerce.Application.DTOs.Profile;

namespace ECommerce.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(
        RegisterDto dto);

    Task<AuthResponseDto?> LoginAsync(
        LoginDto dto);

    Task<AuthResponseDto?> RefreshTokenAsync(
    string refreshToken);

    Task ForgotPasswordAsync(
    ForgotPasswordDto dto);

    Task ResetPasswordAsync(
        ResetPasswordDto dto);

    Task<ProfileDto?> GetProfileAsync(
    long userId);

    Task UpdateProfileAsync(
        long userId,
        ProfileDto dto);
}