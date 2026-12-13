using ECommerce.Application.DTOs.Authentication;
using ECommerce.Application.DTOs.Profile;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Generators;
using StackExchange.Redis;
using System.Data;

namespace ECommerce.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;

    private readonly IEmailService _emailService;

    public AuthService(
      ApplicationDbContext context,
      IJwtTokenService jwtTokenService,
      IEmailService emailService)
    {
        _context = context;
        _jwtTokenService = jwtTokenService;
        _emailService = emailService;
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

        var customerRole = await _context.Roles
            .SingleAsync(x => x.Name == "Customer");

        var userRole = new UserRole
        {
            UserId = user.Id,
            RoleId = customerRole.Id
        };

        _context.UserRoles.Add(userRole);

        await _context.SaveChangesAsync();

        var role = customerRole.Name;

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
           role),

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

        var role = await _context.UserRoles
     .Where(x => x.UserId == user.Id)
     .Select(x => x.Role.Name)
     .FirstOrDefaultAsync()
     ?? "Customer";

        return new AuthResponseDto
        {
            Email = user.Email,
            Token = _jwtTokenService.GenerateToken(user.Id, user.Email, role),
            RefreshToken = refreshToken,
            Role = role,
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

        var role = await _context.UserRoles
    .Where(x => x.UserId == user.Id)
    .Select(x => x.Role.Name)
    .FirstOrDefaultAsync()
    ?? "Customer";


        var newAccessToken =
       _jwtTokenService.GenerateToken(
           user.Id,
           user.Email,
           role);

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

    public async Task ForgotPasswordAsync(
       ForgotPasswordDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x =>
                x.Email == dto.Email);

        if (user == null)
        {
            return;
        }

        user.PasswordResetToken =
            Guid.NewGuid().ToString();

        user.PasswordResetTokenExpiryUtc =
            DateTime.UtcNow.AddHours(1);

        await _context.SaveChangesAsync();

        var resetLink =
            $"https://localhost:7174/Account/ResetPassword?" +
            $"email={Uri.EscapeDataString(user.Email)}" +
            $"&token={Uri.EscapeDataString(user.PasswordResetToken)}";

        await _emailService.SendEmailAsync(
            user.Email,
            "Reset Password",
            $@"
        <h2>Password Reset Request</h2>

        <p>
            You requested a password reset.
        </p>

        <p>
            Click the button below:
        </p>

        <a href='{resetLink}'
           style='background:#2563EB;
                  padding:12px 20px;
                  color:white;
                  text-decoration:none;
                  border-radius:8px;'>

            Reset Password

        </a>

        <p>
            This link expires in 1 hour.
        </p>
        ");
    }

    public async Task ResetPasswordAsync(
    ResetPasswordDto dto)
    {
        var user =
            await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Email == dto.Email &&
                    x.PasswordResetToken == dto.Token);

        if (user == null)
        {
            throw new Exception(
                "Invalid reset token.");
        }

        if (user.PasswordResetTokenExpiryUtc <
            DateTime.UtcNow)
        {
            throw new Exception(
                "Reset token expired.");
        }

        user.PasswordHash =
            BCrypt.Net.BCrypt.HashPassword(
                dto.NewPassword);

        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiryUtc = null;

        await _context.SaveChangesAsync();
    }
    public async Task<ProfileDto?> GetProfileAsync(
    long userId)
    {
        return await _context.Users
            .Where(x => x.Id == userId)
            .Select(x => new ProfileDto
            {
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                PhoneNumber = x.PhoneNumber,
                AlternatePhoneNumber =
                    x.AlternatePhoneNumber,
                ProfileImageUrl =
                    x.ProfileImageUrl,
                AddressLine1 =
                    x.AddressLine1,
                AddressLine2 =
                    x.AddressLine2,
                City = x.City,
                State = x.State,
                Country = x.Country,
                PostalCode = x.PostalCode,
                MemberSince =
                    x.CreatedAtUtc
            })
            .FirstOrDefaultAsync();
    }

    public async Task UpdateProfileAsync(
    long userId,
    ProfileDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x =>
                x.Id == userId);

        if (user == null)
        {
            throw new Exception(
                "User not found.");
        }

        user.FirstName =
            dto.FirstName;

        user.LastName =
            dto.LastName;

        user.PhoneNumber =
            dto.PhoneNumber;

        user.AlternatePhoneNumber =
            dto.AlternatePhoneNumber;

        user.AddressLine1 =
            dto.AddressLine1;

        user.AddressLine2 =
            dto.AddressLine2;

        user.City =
            dto.City;

        user.State =
            dto.State;

        user.Country =
            dto.Country;

        user.PostalCode =
            dto.PostalCode;

        user.ProfileImageUrl =
    dto.ProfileImageUrl;

        await _context.SaveChangesAsync();
    }
}