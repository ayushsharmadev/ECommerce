using ECommerce.Application.DTOs.Admin;

namespace ECommerce.Application.Interfaces;

public interface IAdminLanguageService
{
    Task<List<AdminLanguageDto>> GetLanguagesAsync();
    Task<bool> SetStatusAsync(long id, bool isActive);
}
