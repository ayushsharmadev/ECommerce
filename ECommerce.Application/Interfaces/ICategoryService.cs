using ECommerce.Application.DTOs.Categories;

namespace ECommerce.Application.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync();
    Task<CategoryDto> CreateAsync(CreateCategoryDto dto);
    Task<CategoryDto?> GetByIdAsync(long id);
    Task UpdateAsync(long id, CreateCategoryDto dto);
    Task DeleteAsync(long id);
}