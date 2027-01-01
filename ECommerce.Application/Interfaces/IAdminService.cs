using ECommerce.Application.DTOs.Admin;

namespace ECommerce.Application.Interfaces;

public interface IAdminService
{
    Task<AdminDashboardDto> GetDashboardAsync();

    Task<PagedResultDto<AdminProductListDto>> GetProductsAsync(AdminProductFilterDto filter);

    Task CreateProductAsync(CreateProductDto dto);

    Task<AdminProductListDto?> GetProductAsync(long id);

    Task UpdateProductAsync(long id, CreateProductDto dto);

    Task DeleteProductAsync(long id);

    Task<List<AdminTranslationDto>>GetTranslationsAsync();

    Task<List<AdminLanguageKeyDto>> GetLanguageKeysAsync();

    Task CreateLanguageKeyAsync(CreateLanguageKeyDto dto);

    Task<List<AdminCategoryDto>> GetCategoriesAsync();

    Task CreateCategoryAsync(CreateCategoryDto dto);

    Task<PagedResultDto<AdminOrderDto>> GetOrdersAsync(int page = 1, int pageSize = 20);

    Task<List<AdminUserDto>> GetUsersAsync();

    Task UpdateOrderStatusAsync(long orderId, string status, string? reason);

    Task<string?> ToggleUserStatusAsync(long targetUserId, long currentAdminId);
    Task<string?> ToggleAdminRoleAsync(long targetUserId, long currentAdminId);

    Task<AdminOrderDetailsDto?> GetOrderDetailsAsync(long orderId);

    Task<TranslationEditorDto?> GetTranslationByIdAsync(long id);

    Task<string?> CreateTranslationAsync(SaveTranslationDto dto);

    Task<string?> UpdateTranslationAsync(long id, SaveTranslationDto dto);

    Task<TranslationPageDto> GetTranslationsPageAsync(int page, int pageSize, string? search, long? languageId);

}
