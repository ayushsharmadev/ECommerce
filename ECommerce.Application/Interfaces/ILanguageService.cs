using ECommerce.Application.DTOs.Localization;

namespace ECommerce.Application.Interfaces;

public interface ILanguageService
{
    Task<List<LanguageDto>> GetAllAsync();
    Task<LanguageDto> CreateAsync(LanguageDto dto);
    Task DeleteAsync(long id);
    Task SetDefaultAsync(long id);
    Task<string?> SetStatusAsync(long id, bool isActive);
}
