using ECommerce.Application.DTOs.Admin;
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public sealed class AdminLanguageService : IAdminLanguageService
{
    private readonly ApplicationDbContext _context;

    public AdminLanguageService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<AdminLanguageDto>> GetLanguagesAsync()
    {
        return await _context.Languages
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.IsDefault)
            .ThenBy(x => x.Name)
            .Select(x => new AdminLanguageDto
            {
                Id = x.Id,
                Name = x.Name,
                CultureCode = x.CultureCode,
                IsDefault = x.IsDefault,
                IsActive = x.IsActive
            })
            .ToListAsync();
    }

    public async Task<bool> SetStatusAsync(long id, bool isActive)
    {
        var language = await _context.Languages
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (language == null)
            return false;

        if (language.IsDefault && !isActive)
            return false;

        if (isActive)
        {
            var totalKeys = await _context.LanguageKeys
                .CountAsync(x => !x.IsDeleted);

            var translatedKeys = await _context.Translations
                .Where(x => x.LanguageId == id && !x.IsDeleted)
                .Select(x => x.LanguageKeyId)
                .Distinct()
                .CountAsync();

            if (translatedKeys < totalKeys)
                return false;
        }

        language.IsActive = isActive;
        await _context.SaveChangesAsync();
        return true;
    }
}