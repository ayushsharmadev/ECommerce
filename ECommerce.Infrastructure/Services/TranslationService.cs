using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ECommerce.Infrastructure.Services;

public class TranslationService : ITranslationService
{
    private readonly ApplicationDbContext _context;

    private readonly IMemoryCache _cache;

    public TranslationService( ApplicationDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<string> TranslateAsync(string key, string cultureCode)
    {
        var cacheKey = $"translation_{cultureCode}_{key}";

        if (_cache.TryGetValue(cacheKey, out string? value))
            return value ?? key;

        var translation = await _context.Translations
            .Include(x => x.Language)
            .Include(x => x.LanguageKey)
            .FirstOrDefaultAsync(x =>
                x.LanguageKey.Name == key &&
                x.Language.CultureCode == cultureCode);

        var result = translation?.Value ?? key;

        _cache.Set(cacheKey, result, TimeSpan.FromHours(1));

        return result;
    }
}