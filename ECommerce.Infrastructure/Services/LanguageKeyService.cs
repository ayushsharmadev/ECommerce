using ECommerce.Application.DTOs.Localization;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public class LanguageKeyService : ILanguageKeyService
{
    private readonly ApplicationDbContext _context;

    public LanguageKeyService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<LanguageKeyDto>> GetAllAsync()
    {
        return await _context.LanguageKeys
            .OrderBy(x => x.Name)
            .Select(x => new LanguageKeyDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description
            })
            .ToListAsync();
    }

    public async Task<LanguageKeyDto> CreateAsync(LanguageKeyDto dto)
    {
        var exists = await _context.LanguageKeys.AnyAsync(x => x.Name == dto.Name);

        if (exists)
            throw new Exception("Language key already exists.");

        var entity = new LanguageKey
        {
            Name = dto.Name ,
            Description = dto.Description
        };

        _context.LanguageKeys.Add(entity);

        await _context.SaveChangesAsync();

        dto.Id = entity.Id;

        return dto;
    }

    public async Task DeleteAsync(long id)
    {
        var entity = await _context.LanguageKeys.FirstOrDefaultAsync(x => x.Id == id);

        if (entity == null)
            return;

        _context.LanguageKeys.Remove(entity);

        await _context.SaveChangesAsync();
    }
}