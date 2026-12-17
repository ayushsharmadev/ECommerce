using ECommerce.Application.DTOs.Categories;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;

    public CategoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryDto>> GetAllAsync()
    {
        return await _context.Categories
            .Where(x => !x.IsDeleted)
            .Select(x => new CategoryDto
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug,
                ParentCategoryId = x.ParentCategoryId,
                IsActive = x.IsActive
            })
            .ToListAsync();
    }

    public async Task<CategoryDto> CreateAsync(
        CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Slug = dto.Slug,
            ParentCategoryId = dto.ParentCategoryId,
            IsActive = dto.IsActive,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Categories.Add(category);

        await _context.SaveChangesAsync();

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            ParentCategoryId = category.ParentCategoryId
        };
    }

    public async Task<CategoryDto?> GetByIdAsync(long id)
    {
        return await _context.Categories
            .Where(x => x.Id == id)
            .Select(x => new CategoryDto
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug,
                ParentCategoryId = x.ParentCategoryId,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync();
    }

    public async Task UpdateAsync(
    long id,
    CreateCategoryDto dto)
    {
        var category =
            await _context.Categories
                .FirstOrDefaultAsync(x => x.Id == id);

        if (category == null)
            return;

        category.Name = dto.Name;
        category.Slug = dto.Slug;
        category.ParentCategoryId = dto.ParentCategoryId;
        category.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var category =
            await _context.Categories
                .FirstOrDefaultAsync(x => x.Id == id);

        if (category == null)
            return;

        category.IsDeleted = true;

        await _context.SaveChangesAsync();
    }
}