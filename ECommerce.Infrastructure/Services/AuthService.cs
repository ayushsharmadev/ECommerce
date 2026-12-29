using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Authentication;
using ECommerce.Application.DTOs.Profile;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace ECommerce.Infrastructure.Services;

public sealed class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;

    public AuthService(ApplicationDbContext context, IJwtTokenService jwtTokenService, IEmailService emailService, IConfiguration configuration)
    {
        _context = context;
        _jwtTokenService = jwtTokenService;
        _emailService = emailService;
        _configuration = configuration;
    }

    private static string GenerateSecureToken()
    {
        return Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    }

    private static string HashToken(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }

    private async Task<string> GetRoleAsync(long userId)
    {
        return await _context.UserRoles.AsNoTracking()
            .Where(x => x.UserId == userId)
            .Select(x => x.Role.Name)
            .FirstOrDefaultAsync() ?? throw new AuthOperationException("UserRoleNotFound");
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim();
        var exists = await _context.Users.AnyAsync(x => x.Email == email);

        if (exists)
            throw new AuthOperationException("EmailAlreadyExists");

        var customerRole = await _context.Roles.AsNoTracking()
            .SingleAsync(x => x.Name == "Customer");

        var refreshToken = GenerateSecureToken();

        var user = new User
        {
            Email = email,
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            RefreshToken = HashToken(refreshToken),
            RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7)
        };

        user.UserRoles.Add(new UserRole
        {
            RoleId = customerRole.Id,
            User = user
        });

        _context.Users.Add(user);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql && (sql.Number == 2601 || sql.Number == 2627))
        {
            throw new AuthOperationException("EmailAlreadyExists");
        }

        return new AuthResponseDto
        {
            Email = user.Email,
            Role = customerRole.Name,
            Token = _jwtTokenService.GenerateToken(user.Id, user.Email, customerRole.Name, user.IsActive),
            RefreshToken = refreshToken
        };
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim();
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == email);

        if (user == null)
            return null;

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return null;

        if (!user.IsActive)
            return new AuthResponseDto { ErrorMessage = "AccountInactiveMessage" };

        var role = await GetRoleAsync(user.Id);
        var refreshToken = GenerateSecureToken();

        user.RefreshToken = HashToken(refreshToken);
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            Email = user.Email,
            Role = role,
            Token = _jwtTokenService.GenerateToken(user.Id, user.Email, role, user.IsActive),
            RefreshToken = refreshToken
        };
    }

    public async Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return null;

        var tokenHash = HashToken(refreshToken);
        var now = DateTime.UtcNow;

        var user = await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(x => x.RefreshToken == tokenHash &&
                x.RefreshTokenExpiryTime > now && x.IsActive);

        if (user == null)
            return null;

        var newRefreshToken = GenerateSecureToken();
        var newTokenHash = HashToken(newRefreshToken);

        var updated = await _context.Users
            .Where(x => x.Id == user.Id && x.RefreshToken == tokenHash &&
                x.RefreshTokenExpiryTime > now && x.IsActive)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.RefreshToken, newTokenHash)
                .SetProperty(x => x.RefreshTokenExpiryTime, DateTime.UtcNow.AddDays(7)));

        if (updated != 1)
            return null;

        var role = await GetRoleAsync(user.Id);

        return new AuthResponseDto
        {
            Email = user.Email,
            Role = role,
            Token = _jwtTokenService.GenerateToken(user.Id, user.Email, role, true),
            RefreshToken = newRefreshToken
        };
    }

    public async Task<bool> RevokeRefreshTokenAsync(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return false;

        var tokenHash = HashToken(refreshToken);

        var updated = await _context.Users
            .Where(x => x.RefreshToken == tokenHash)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.RefreshToken, (string?)null)
                .SetProperty(x => x.RefreshTokenExpiryTime, (DateTime?)null));

        return updated == 1;
    }

    public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var email = dto.Email.Trim();
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == email && x.IsActive);

        if (user == null)
            return;

        // Email delivery must be configured before issuing a usable reset link.
        //if (!_configuration.GetValue<bool>("EmailSettings:Enabled"))
        //    throw new AuthOperationException("EmailDeliveryUnavailable");

        var webBaseUrl = _configuration["WebSettings:BaseUrl"];

        if (!Uri.TryCreate(webBaseUrl, UriKind.Absolute, out var baseUri) || baseUri.Scheme != Uri.UriSchemeHttps)
            throw new AuthOperationException("PasswordResetConfigurationInvalid");

        var token = GenerateSecureToken();
        var resetTokenHash = HashToken(token);

        var resetLink = new Uri(baseUri,
            $"Account/ResetPassword?email={Uri.EscapeDataString(user.Email)}&token={Uri.EscapeDataString(token)}");

        user.PasswordResetToken = resetTokenHash;
        user.PasswordResetTokenExpiryUtc = DateTime.UtcNow.AddHours(1);

        await _context.SaveChangesAsync();

        // Email templates should use your configured localization/template provider.
        await _emailService.SendEmailAsync(user.Email, "PasswordResetSubject",
            $"PasswordResetLink: {resetLink}");
    }

    public async Task ResetPasswordAsync(ResetPasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Token))
            throw new AuthOperationException("InvalidResetToken");

        var tokenHash = HashToken(dto.Token);
        var now = DateTime.UtcNow;
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

        var updated = await _context.Users
            .Where(x => x.Email == dto.Email.Trim() &&
                x.PasswordResetToken == tokenHash &&
                x.PasswordResetTokenExpiryUtc > now &&
                x.IsActive)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.PasswordHash, passwordHash)
                .SetProperty(x => x.PasswordResetToken, (string?)null)
                .SetProperty(x => x.PasswordResetTokenExpiryUtc, (DateTime?)null)
                .SetProperty(x => x.RefreshToken, (string?)null)
                .SetProperty(x => x.RefreshTokenExpiryTime, (DateTime?)null));

        if (updated != 1)
            throw new AuthOperationException("InvalidResetToken");
    }

    public async Task<ProfileDto?> GetProfileAsync(long userId)
    {
        return await _context.Users.AsNoTracking()
            .Where(x => x.Id == userId)
            .Select(x => new ProfileDto
            {
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                PhoneNumber = x.PhoneNumber,
                AlternatePhoneNumber = x.AlternatePhoneNumber,
                ProfileImageUrl = x.ProfileImageUrl,
                AddressLine1 = x.AddressLine1,
                AddressLine2 = x.AddressLine2,
                City = x.City,
                State = x.State,
                Country = x.Country,
                PostalCode = x.PostalCode,
                MemberSince = x.CreatedAtUtc
            })
            .FirstOrDefaultAsync();
    }

    public async Task UpdateProfileAsync(long userId, ProfileDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);

        if (user == null)
            throw new AuthOperationException("UserNotFound");

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.PhoneNumber = dto.PhoneNumber;
        user.AlternatePhoneNumber = dto.AlternatePhoneNumber;
        user.AddressLine1 = dto.AddressLine1;
        user.AddressLine2 = dto.AddressLine2;
        user.City = dto.City;
        user.State = dto.State;
        user.Country = dto.Country;
        user.PostalCode = dto.PostalCode;
        user.ProfileImageUrl = dto.ProfileImageUrl;

        await _context.SaveChangesAsync();
    }
}