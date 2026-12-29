using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Categories;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public sealed class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;

    public CategoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryDto>> GetAllAsync()
    {
        return await _context.Categories.AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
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

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var name = dto.Name?.Trim() ?? string.Empty;
        var slug = dto.Slug?.Trim().ToLowerInvariant() ?? string.Empty;

        ValidateDetails(name, slug);
        await ValidateParentAsync(dto.ParentCategoryId, null);

        if (await _context.Categories.AnyAsync(x => x.Slug == slug))
            throw new CatalogOperationException("CategorySlugAlreadyExists");

        var category = new Category
        {
            Name = name,
            Slug = slug,
            ParentCategoryId = dto.ParentCategoryId,
            IsActive = dto.IsActive,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return ToDto(category);
    }

    public async Task<CategoryDto?> GetByIdAsync(long id)
    {
        return await _context.Categories.AsNoTracking()
            .Where(x => x.Id == id && !x.IsDeleted)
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

    public async Task UpdateAsync(long id, CreateCategoryDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var category = await _context.Categories
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (category == null)
            throw new CatalogOperationException("CategoryNotFound");

        var name = dto.Name?.Trim() ?? string.Empty;
        var slug = dto.Slug?.Trim().ToLowerInvariant() ?? string.Empty;

        ValidateDetails(name, slug);
        await ValidateParentAsync(dto.ParentCategoryId, id);

        if (await _context.Categories.AnyAsync(x => x.Id != id && x.Slug == slug))
            throw new CatalogOperationException("CategorySlugAlreadyExists");

        category.Name = name;
        category.Slug = slug;
        category.ParentCategoryId = dto.ParentCategoryId;
        category.IsActive = dto.IsActive;
        category.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (category == null)
            throw new CatalogOperationException("CategoryNotFound");

        var hasChildren = await _context.Categories
            .AnyAsync(x => x.ParentCategoryId == id && !x.IsDeleted);

        if (hasChildren)
            throw new CatalogOperationException("CategoryHasChildren");

        var hasProducts = await _context.Products
            .AnyAsync(x => x.CategoryId == id);

        if (hasProducts)
            throw new CatalogOperationException("CategoryHasProducts");

        category.IsDeleted = true;
        category.DeletedAtUtc = DateTime.UtcNow;
        category.IsActive = false;

        await _context.SaveChangesAsync();
    }

    private static void ValidateDetails(string name, string slug)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 200)
            throw new CatalogOperationException("InvalidCategoryName");

        if (string.IsNullOrWhiteSpace(slug) || slug.Length > 250)
            throw new CatalogOperationException("InvalidCategorySlug");
    }

    private async Task ValidateParentAsync(long? parentId, long? categoryId)
    {
        if (!parentId.HasValue)
            return;

        if (parentId.Value <= 0 || parentId == categoryId)
            throw new CatalogOperationException("InvalidParentCategory");

        var visited = new HashSet<long>();
        var currentId = parentId;

        while (currentId.HasValue)
        {
            if (!visited.Add(currentId.Value) || currentId == categoryId)
                throw new CatalogOperationException("CategoryHierarchyCycle");

            var parent = await _context.Categories.AsNoTracking()
                .Where(x => x.Id == currentId.Value && !x.IsDeleted)
                .Select(x => new { x.ParentCategoryId, x.IsActive })
                .FirstOrDefaultAsync();

            if (parent == null || !parent.IsActive)
                throw new CatalogOperationException("InvalidParentCategory");

            currentId = parent.ParentCategoryId;
        }
    }

    private static CategoryDto ToDto(Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            ParentCategoryId = category.ParentCategoryId,
            IsActive = category.IsActive
        };
    }
}   