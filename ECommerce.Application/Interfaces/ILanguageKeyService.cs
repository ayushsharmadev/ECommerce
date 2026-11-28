using ECommerce.Application.DTOs.Localization;

namespace ECommerce.Application.Interfaces;

public interface ILanguageKeyService
{
    Task<List<LanguageKeyDto>> GetAllAsync();

    Task<LanguageKeyDto> CreateAsync(LanguageKeyDto dto);

    Task DeleteAsync(long id);
}