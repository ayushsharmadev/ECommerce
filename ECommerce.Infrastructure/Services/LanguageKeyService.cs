using ECommerce.Application.DTOs.Localization;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public sealed class LanguageKeyService : ILanguageKeyService
{
    private readonly ApplicationDbContext _context;

    public LanguageKeyService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<LanguageKeyDto>> GetAllAsync()
    {
        return await _context.LanguageKeys
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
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
        ArgumentNullException.ThrowIfNull(dto);

        var name = dto.Name?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("LanguageKeyNameRequired");

        if (name.Length > 250)
            throw new ArgumentException("InvalidLanguageKeyName");

        var exists = await _context.LanguageKeys
            .AnyAsync(x => x.Name == name);

        if (exists)
            throw new InvalidOperationException("LanguageKeyAlreadyExists");

        var entity = new LanguageKey
        {
            Name = name,
            Description = dto.Description?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.LanguageKeys.Add(entity);
        await _context.SaveChangesAsync();

        return new LanguageKeyDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description
        };
    }

    public async Task DeleteAsync(long id)
    {
        var entity = await _context.LanguageKeys
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (entity == null)
            return;

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }
}