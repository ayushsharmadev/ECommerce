using ECommerce.Application.DTOs.Localization;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ECommerce.Infrastructure.Services;

public sealed class GoogleTranslateImportService : IGoogleTranslateImportService
{
    private const int MaxItemsPerRequest = 20;
    private const int MaxCharactersPerRequest = 3500;
    private const int MaxSourceLength = 500;
    private const int MaxTranslationLength = 4000;

    private static readonly SemaphoreSlim ImportLock = new(1, 1);

    private readonly ApplicationDbContext _context;
    private readonly HttpClient _httpClient;
    private readonly ILogger<GoogleTranslateImportService> _logger;

    public GoogleTranslateImportService(
        ApplicationDbContext context,
        HttpClient httpClient,
        ILogger<GoogleTranslateImportService> logger)
    {
        _context = context;
        _httpClient = httpClient;
        _logger = logger;
    }

    // ============================================================
    // LANGUAGE CODE NORMALIZATION
    // ============================================================

    private static string NormalizeLanguageCode(string culture)
    {
        if (string.IsNullOrWhiteSpace(culture))
            throw new ArgumentException("Language code is required.");

        var code = culture.Trim().Replace('_', '-');

        if (code.Equals("zh-CN", StringComparison.OrdinalIgnoreCase))
            return "zh-CN";

        if (code.Equals("zh-TW", StringComparison.OrdinalIgnoreCase))
            return "zh-TW";

        code = code.Split('-')[0].ToLowerInvariant();

        if (!Regex.IsMatch(code, "^[a-z]{2,3}$"))
            throw new ArgumentException("Invalid language code.");

        return code;
    }

    // ============================================================
    // IMPORT ENTRY POINT
    // ============================================================

    public async Task<TranslationImportResultDto> ImportMissingAsync(
        long languageId,
        CancellationToken cancellationToken)
    {
        if (!await ImportLock.WaitAsync(0, cancellationToken))
        {
            return new TranslationImportResultDto
            {
                ErrorKey = "TranslationImportBusy"
            };
        }

        try
        {
            return await ProcessImportAsync(languageId, cancellationToken);
        }
        finally
        {
            ImportLock.Release();
        }
    }

    // ============================================================
    // PROCESS ALL MISSING TRANSLATIONS
    // ============================================================

    private async Task<TranslationImportResultDto> ProcessImportAsync(
        long languageId,
        CancellationToken cancellationToken)
    {
        var target = await _context.Languages
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == languageId && !x.IsDeleted,
                cancellationToken);

        if (target == null)
            return Failure("LanguageNotFound");

        if (target.IsDefault || target.IsActive)
            return Failure("TranslationImportRequiresInactiveLanguage");

        var source = await _context.Languages
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.IsDefault && x.IsActive && !x.IsDeleted,
                cancellationToken);

        if (source == null)
            return Failure("DefaultLanguageNotFound");

        string sourceCode;
        string targetCode;

        try
        {
            sourceCode = NormalizeLanguageCode(source.CultureCode);
            targetCode = NormalizeLanguageCode(target.CultureCode);
        }
        catch (ArgumentException)
        {
            return Failure("InvalidTranslationLanguage");
        }

        if (sourceCode != "en")
            return Failure("EnglishSourceRequired");

        if (sourceCode == targetCode)
            return Failure("InvalidTranslationLanguage");

        var totalKeys = await _context.LanguageKeys
            .CountAsync(x => !x.IsDeleted, cancellationToken);

        var missingQuery =
            from key in _context.LanguageKeys.AsNoTracking()
            join english in _context.Translations.AsNoTracking()
                on key.Id equals english.LanguageKeyId
            where !key.IsDeleted
                && english.LanguageId == source.Id
                && !english.IsDeleted
                && english.Value != null
                && english.Value.Trim() != ""
                && !_context.Translations.Any(t =>
                    t.LanguageId == languageId &&
                    t.LanguageKeyId == key.Id &&
                    !t.IsDeleted &&
                    t.Value != null &&
                    t.Value.Trim() != "")
            select new
            {
                KeyId = key.Id,
                Text = english.Value
            };

        var missing = await missingQuery
            .OrderBy(x => x.KeyId)
            .ToListAsync(cancellationToken);

        if (missing.Count == 0)
        {
            return CreateResult(
                0,
                0,
                totalKeys,
                null);
        }

        // Never submit Razor placeholders, HTML, or oversized values.
        var eligible = missing
            .Where(x => IsSafeSource(x.Text))
            .Select(x => new TranslationItem(x.KeyId, x.Text))
            .ToList();

        if (eligible.Count == 0)
        {
            return CreateResult(
                0,
                missing.Count,
                totalKeys,
                "TranslationManualReviewRequired");
        }

        var groups = BuildGroups(eligible);

        var imported = 0;

        _logger.LogInformation(
            "Starting bulk translation. LanguageId: {LanguageId}, Eligible: {Eligible}, Groups: {Groups}",
            languageId,
            eligible.Count,
            groups.Count);

        // ========================================================
        // PROCESS PROVIDER GROUPS
        // ========================================================

        foreach (var group in groups)
        {
            cancellationToken.ThrowIfCancellationRequested();

            IReadOnlyList<string> translatedTexts;

            try
            {
                translatedTexts = await TranslateBatchAsync(
                    group.Select(x => x.Text).ToArray(),
                    sourceCode,
                    targetCode,
                    cancellationToken);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Translation provider timed out.");

                return CreateResult(
                    imported,
                    missing.Count - imported,
                    totalKeys,
                    "TranslationProviderUnavailable");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Translation provider failed. StatusCode: {StatusCode}",
                    ex.StatusCode);

                return CreateResult(
                    imported,
                    missing.Count - imported,
                    totalKeys,
                    "TranslationProviderUnavailable");
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Unexpected bulk translation response.");

                return CreateResult(
                    imported,
                    missing.Count - imported,
                    totalKeys,
                    "TranslationProviderUnavailable");
            }

            if (translatedTexts.Count != group.Count)
            {
                _logger.LogWarning(
                    "Translation count mismatch. Expected: {Expected}, Received: {Received}",
                    group.Count,
                    translatedTexts.Count);

                return CreateResult(
                    imported,
                    missing.Count - imported,
                    totalKeys,
                    "TranslationProviderUnavailable");
            }

            // ====================================================
            // VALIDATE THE ENTIRE GROUP BEFORE SAVING
            // ====================================================

            var validated = new List<(long KeyId, string Value)>();

            for (var i = 0; i < group.Count; i++)
            {
                var translated = translatedTexts[i]?.Trim();

                if (string.IsNullOrWhiteSpace(translated) ||
                    translated.Length > MaxTranslationLength ||
                    ContainsUnsafeFormatting(translated))
                {
                    _logger.LogWarning(
                        "Bulk translation validation failed. KeyId: {KeyId}",
                        group[i].KeyId);

                    return CreateResult(
                        imported,
                        missing.Count - imported,
                        totalKeys,
                        "TranslationManualReviewRequired");
                }

                validated.Add((group[i].KeyId, translated));
            }

            // ====================================================
            // SAVE VALIDATED VALUES
            // ====================================================

            try
            {
                var keyIds = validated.Select(x => x.KeyId).ToArray();

                var existing = await _context.Translations
                    .Where(x =>
                        x.LanguageId == languageId &&
                        keyIds.Contains(x.LanguageKeyId))
                    .ToDictionaryAsync(
                        x => x.LanguageKeyId,
                        cancellationToken);

                var groupImported = 0;

                foreach (var item in validated)
                {
                    if (existing.TryGetValue(item.KeyId, out var translation))
                    {
                        if (!translation.IsDeleted &&
                            !string.IsNullOrWhiteSpace(translation.Value))
                        {
                            continue;
                        }

                        translation.Value = item.Value;
                        translation.IsDeleted = false;
                    }
                    else
                    {
                        _context.Translations.Add(new Translation
                        {
                            LanguageId = languageId,
                            LanguageKeyId = item.KeyId,
                            Value = item.Value,
                            CreatedAtUtc = DateTime.UtcNow
                        });
                    }

                    groupImported++;
                }

                await _context.SaveChangesAsync(cancellationToken);

                imported += groupImported;

                _context.ChangeTracker.Clear();

                _logger.LogInformation(
                    "Bulk translation group saved. LanguageId: {LanguageId}, Imported: {Imported}",
                    languageId,
                    groupImported);
            }
            catch (DbUpdateException ex)
            {
                _context.ChangeTracker.Clear();

                _logger.LogError(
                    ex,
                    "Failed to save translation group.");

                return CreateResult(
                    imported,
                    missing.Count - imported,
                    totalKeys,
                    "TranslationImportFailed");
            }
        }

        var remaining = await missingQuery.CountAsync(cancellationToken);

        return CreateResult(
            imported,
            remaining,
            totalKeys,
            remaining == 0
                ? null
                : "TranslationManualReviewRequired");
    }

    // ============================================================
    // BUILD BOUNDED PROVIDER REQUEST GROUPS
    // ============================================================

    private static List<List<TranslationItem>> BuildGroups(
        IReadOnlyList<TranslationItem> items)
    {
        var groups = new List<List<TranslationItem>>();

        var current = new List<TranslationItem>();
        var currentCharacters = 0;

        foreach (var item in items)
        {
            if (current.Count > 0 &&
                (current.Count >= MaxItemsPerRequest ||
                 currentCharacters + item.Text.Length > MaxCharactersPerRequest))
            {
                groups.Add(current);

                current = new List<TranslationItem>();
                currentCharacters = 0;
            }

            current.Add(item);

            currentCharacters += item.Text.Length;
        }

        if (current.Count > 0)
            groups.Add(current);

        return groups;
    }

    // ============================================================
    // BULK TRANSLATION PROVIDER REQUEST
    // ============================================================

    private async Task<IReadOnlyList<string>> TranslateBatchAsync(
        IReadOnlyList<string> texts,
        string source,
        string target,
        CancellationToken cancellationToken)
    {
        if (texts.Count == 0 || texts.Count > MaxItemsPerRequest)
            throw new ArgumentException("Invalid translation batch size.");

        if (texts.Any(x => !IsSafeSource(x)) ||
            texts.Sum(x => x.Length) > MaxCharactersPerRequest)
        {
            throw new ArgumentException("Invalid translation batch content.");
        }

        var url =
            $"translate_a/t?client=chrome" +
            $"&sl={Uri.EscapeDataString(source)}" +
            $"&tl={Uri.EscapeDataString(target)}";

        var values = new List<KeyValuePair<string, string>>
        {
            new("sl", source),
            new("tl", target)
        };

        foreach (var text in texts)
        {
            values.Add(new KeyValuePair<string, string>("q", text));
        }

        using var content = new FormUrlEncodedContent(values);

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = content
        };

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Translation provider returned HTTP {(int)response.StatusCode}.",
                null,
                response.StatusCode);
        }

        // Restrict external response size.
        await response.Content.LoadIntoBufferAsync(
            131072,
            cancellationToken);

        await using var stream =
            await response.Content.ReadAsStreamAsync(cancellationToken);

        using var document = await JsonDocument.ParseAsync(
            stream,
            cancellationToken: cancellationToken);

        var root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Array)
            throw new JsonException("Unexpected bulk translation response.");

        if (root.GetArrayLength() != texts.Count)
            throw new JsonException("Translation response count mismatch.");

        var result = new List<string>(texts.Count);

        foreach (var item in root.EnumerateArray())
        {
            string? translated = null;

            if (item.ValueKind == JsonValueKind.String)
            {
                translated = item.GetString();
            }
            else if (item.ValueKind == JsonValueKind.Array &&
                     item.GetArrayLength() > 0 &&
                     item[0].ValueKind == JsonValueKind.String)
            {
                translated = item[0].GetString();
            }

            if (string.IsNullOrWhiteSpace(translated))
                throw new JsonException("Invalid translated text.");

            if (translated.Length > MaxTranslationLength)
                throw new JsonException("Translation too long.");

            result.Add(translated);
        }

        return result;
    }

    // ============================================================
    // VALIDATION HELPERS
    // ============================================================

    private static bool IsSafeSource(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return false;

        if (text.Length > MaxSourceLength)
            return false;

        return !ContainsUnsafeFormatting(text);
    }

    private static bool ContainsUnsafeFormatting(string text)
    {
        return text.Contains('{') ||
               text.Contains('}') ||
               text.Contains('<') ||
               text.Contains('>');
    }

    // ============================================================
    // RESULT HELPERS
    // ============================================================

    private static TranslationImportResultDto Failure(string errorKey)
    {
        return new TranslationImportResultDto
        {
            ErrorKey = errorKey
        };
    }

    private static TranslationImportResultDto CreateResult(
        int imported,
        int remaining,
        int totalKeys,
        string? errorKey)
    {
        return new TranslationImportResultDto
        {
            Imported = imported,
            Remaining = Math.Max(0, remaining),
            TotalKeys = totalKeys,
            ErrorKey = errorKey
        };
    }

    private sealed record TranslationItem(long KeyId, string Text);
}