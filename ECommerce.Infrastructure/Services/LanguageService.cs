using ECommerce.Application.DTOs.Localization;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public class LanguageService : ILanguageService
{
    private readonly ApplicationDbContext _context;

    public LanguageService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<LanguageDto>> GetAllAsync()
    {
        return await _context.Languages
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.IsDefault)
            .ThenBy(x => x.Name)
            .Select(x => new LanguageDto
            {
                Id = x.Id,
                Name = x.Name,
                CultureCode = x.CultureCode,
                IsDefault = x.IsDefault,
                IsActive = x.IsActive
            })
            .ToListAsync();
    }

    public async Task<LanguageDto> CreateAsync(LanguageDto dto)
    {
        dto.Name = dto.Name?.Trim() ?? string.Empty;
        dto.CultureCode = dto.CultureCode?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.CultureCode))
            throw new ArgumentException("InvalidLanguageDetails");

        if (dto.Name.Length > 100 || dto.CultureCode.Length > 35)
            throw new ArgumentException("InvalidLanguageDetails");

        if (!System.Globalization.CultureInfo.GetCultures(System.Globalization.CultureTypes.AllCultures)
            .Any(x => x.Name.Equals(dto.CultureCode, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("InvalidCultureCode");

        var exists = await _context.Languages
            .AnyAsync(x => x.CultureCode == dto.CultureCode);

        if (exists)
            throw new InvalidOperationException("LanguageAlreadyExists");

        var language = new Language
        {
            Name = dto.Name,
            CultureCode = dto.CultureCode,
            IsDefault = false,
            IsActive = false,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Languages.Add(language);
        await _context.SaveChangesAsync();

        return new LanguageDto
        {
            Id = language.Id,
            Name = language.Name,
            CultureCode = language.CultureCode,
            IsDefault = language.IsDefault,
            IsActive = language.IsActive
        };
    }

    public async Task<string?> SetStatusAsync(long id, bool isActive)
    {
        var language = await _context.Languages
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (language == null)
            return "LanguageNotFound";

        if (language.IsDefault && !isActive)
            return "DefaultLanguageProtected";

        if (language.IsActive == isActive)
            return null;

        if (isActive)
        {
            var hasMissingTranslations = await (
                from key in _context.LanguageKeys.AsNoTracking()
                where !key.IsDeleted
                where !_context.Translations.Any(t =>
                    t.LanguageId == id &&
                    t.LanguageKeyId == key.Id &&
                    !t.IsDeleted &&
                    t.Value != null &&
                    t.Value.Trim() != "")
                select key.Id
            ).AnyAsync();

            if (hasMissingTranslations)
                return "LanguageTranslationsIncomplete";
        }

        language.IsActive = isActive;

        await _context.SaveChangesAsync();

        return null;
    }

    public Task DeleteAsync(long id)
    {
        throw new NotSupportedException("LanguageDeletionDisabled");
    }

    public async Task SetDefaultAsync(long id)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

        var target = await _context.Languages
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && x.IsActive);

        if (target == null)
            throw new InvalidOperationException("InvalidDefaultLanguage");

        var languages = await _context.Languages
            .Where(x => !x.IsDeleted)
            .ToListAsync();

        foreach (var language in languages)
            language.IsDefault = language.Id == id;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}