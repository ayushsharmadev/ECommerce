using ECommerce.Application.DTOs.Authentication;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Generators;

namespace ECommerce.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
      ApplicationDbContext context,
      IJwtTokenService jwtTokenService)
    {
        _context = context;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponseDto> RegisterAsync(
        RegisterDto dto)
    {
        var exists = await _context.Users
            .AnyAsync(x => x.Email == dto.Email);

        if (exists)
            throw new Exception("Email already exists.");

        var user = new User
        {
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(dto.Password),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        var refreshToken =
       Guid.NewGuid().ToString();

        user.RefreshToken =
            refreshToken;

        user.RefreshTokenExpiryTime =
            DateTime.UtcNow.AddDays(7);

        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            Email = user.Email,
            Token =
                _jwtTokenService.GenerateToken(
                    user.Id,
                    user.Email,
                    "Customer"),

            RefreshToken = refreshToken
        };
    }

    public async Task<AuthResponseDto?> LoginAsync(
        LoginDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x =>
                x.Email == dto.Email);

        if (user is null)
            return null;

        var validPassword =
            BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

        if (!validPassword)
            return null;

        var refreshToken =
    Guid.NewGuid().ToString();

        user.RefreshToken =
            refreshToken;

        user.RefreshTokenExpiryTime =
            DateTime.UtcNow.AddDays(7);

        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            Email = user.Email,
            Token = _jwtTokenService.GenerateToken(
    user.Id,
    user.Email,
    "Customer")
        };
    }

    public async Task<AuthResponseDto?>
    RefreshTokenAsync(
        string refreshToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x =>
                x.RefreshToken == refreshToken);

        if (user == null)
            return null;

        if (user.RefreshTokenExpiryTime <
            DateTime.UtcNow)
        {
            return null;
        }

        var newAccessToken =
            _jwtTokenService.GenerateToken(
                user.Id,
                user.Email,
                "Customer");

        var newRefreshToken =
            Guid.NewGuid().ToString();

        user.RefreshToken =
            newRefreshToken;

        user.RefreshTokenExpiryTime =
            DateTime.UtcNow.AddDays(7);

        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            Email = user.Email,
            Token = newAccessToken,
            RefreshToken = newRefreshToken
        };
    }
}