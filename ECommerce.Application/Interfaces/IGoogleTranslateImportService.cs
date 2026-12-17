using ECommerce.Application.DTOs.Localization;

namespace ECommerce.Application.Interfaces;

public interface IGoogleTranslateImportService
{
    Task<TranslationImportResultDto> ImportMissingAsync(
        long languageId,
        CancellationToken cancellationToken);
}