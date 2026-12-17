using ECommerce.Application.DTOs.Authentication;
using ECommerce.Application.DTOs.Profile;
using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(
        RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(
        LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);

        if (result is null)
            return Unauthorized();

        if (!string.IsNullOrWhiteSpace(result.ErrorMessage))
            return BadRequest(result);


        return Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponseDto>>
    Refresh(
        RefreshTokenRequestDto dto)
    {
        var response =
            await _authService
                .RefreshTokenAsync(
                    dto.RefreshToken);

        if (response == null)
            return Unauthorized();

        return Ok(response);
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult>
ForgotPassword(
    ForgotPasswordDto dto)
    {
        await _authService
            .ForgotPasswordAsync(dto);

        return Ok(
            "Password reset token generated.");
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult>
ResetPassword(
    ResetPasswordDto dto)
    {
        await _authService
            .ResetPasswordAsync(dto);

        return Ok(
            "Password reset successful.");
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult>
GetProfile()
    {
        var userId = long.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        var profile =
            await _authService
                .GetProfileAsync(
                    userId);

        return Ok(profile);
    }

    [Authorize]
    [HttpPut("profile")]
    public async Task<IActionResult>
UpdateProfile(
    ProfileDto dto)
    {
        var userId = long.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        await _authService
            .UpdateProfileAsync(
                userId,
                dto);

        return NoContent();
    }
}