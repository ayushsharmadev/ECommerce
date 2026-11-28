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
            .OrderBy(x => x.Name)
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
        var exists = await _context.Languages
            .AnyAsync(x => x.CultureCode == dto.CultureCode);

        if (exists)
            throw new Exception("Language already exists.");

        var language = new Language
        {
            Name = dto.Name,
            CultureCode = dto.CultureCode,
            IsDefault = false,
            IsActive = true
        };

        _context.Languages.Add(language);

        await _context.SaveChangesAsync();

        dto.Id = language.Id;

        return dto;
    }

    public async Task DeleteAsync(long id)
    {
        var language = await _context.Languages
            .FirstOrDefaultAsync(x => x.Id == id);

        if (language == null)
            return;

        _context.Languages.Remove(language);

        await _context.SaveChangesAsync();
    }

    public async Task SetDefaultAsync(long id)
    {
        var languages = await _context.Languages.ToListAsync();

        foreach (var language in languages)
        {
            language.IsDefault = language.Id == id;
        }

        await _context.SaveChangesAsync();
    }
}