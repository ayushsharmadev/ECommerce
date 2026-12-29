using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<ProductDto>> GetAllAsync(PagedRequestDto request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var query = _context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();

            query = query.Where(x =>
                x.Name.Contains(search) ||
                x.Slug.Contains(search));
        }

        if (request.CategoryId.HasValue && request.CategoryId.Value > 0)
            query = query.Where(x => x.CategoryId == request.CategoryId.Value);

        if (request.MinPrice.HasValue)
            query = query.Where(x => x.Price >= request.MinPrice.Value);

        if (request.MaxPrice.HasValue)
            query = query.Where(x => x.Price <= request.MaxPrice.Value);

        query = request.SortBy?.ToLowerInvariant() switch
        {
            "name" => query.OrderBy(x => x.Name).ThenBy(x => x.Id),
            "priceasc" => query.OrderBy(x => x.Price).ThenBy(x => x.Id),
            "pricedesc" => query.OrderByDescending(x => x.Price).ThenBy(x => x.Id),
            "newest" => query.OrderByDescending(x => x.CreatedAtUtc).ThenByDescending(x => x.Id),
            "featured" => query.OrderByDescending(x => x.IsFeatured).ThenByDescending(x => x.Id),
            _ => query.OrderByDescending(x => x.Id)
        };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip(((long)request.PageNumber - 1) * request.PageSize > int.MaxValue
                ? int.MaxValue
                : (request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new ProductDto
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug,
                Description = x.Description,
                Price = x.Price,
                CategoryName = x.Category.Name,
                StockQuantity = x.Inventory != null ? x.Inventory.QuantityAvailable : 0,
                PrimaryImageUrl = x.ProductImages
                    .OrderBy(p => p.DisplayOrder)
                    .Select(p => p.ImageUrl)
                    .FirstOrDefault(),
                IsFeatured = x.IsFeatured,
                DiscountPercentage = x.DiscountPercentage
            })
            .ToListAsync();

        return new PagedResultDto<ProductDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var name = dto.Name?.Trim() ?? string.Empty;
        var slug = dto.Slug?.Trim().ToLowerInvariant() ?? string.Empty;
        var sku = dto.SKU?.Trim().ToUpperInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name) || name.Length > 200)
            throw new ArgumentException("InvalidProductName");

        if (string.IsNullOrWhiteSpace(slug) || slug.Length > 250)
            throw new ArgumentException("InvalidProductSlug");

        if (string.IsNullOrWhiteSpace(sku) || sku.Length > 100)
            throw new ArgumentException("InvalidSku");

        if (dto.Price <= 0)
            throw new ArgumentException("InvalidProductPrice");

        if (dto.StockQuantity < 0)
            throw new ArgumentException("InvalidStockQuantity");

        if (dto.DiscountPercentage < 0 || dto.DiscountPercentage > 100)
            throw new ArgumentException("InvalidDiscountPercentage");

        var categoryExists = await _context.Categories
            .AnyAsync(x => x.Id == dto.CategoryId && !x.IsDeleted && x.IsActive);

        if (!categoryExists)
            throw new ArgumentException("InvalidCategory");

        if (await _context.Products.AnyAsync(x => x.SKU == sku))
            throw new ProductOperationException("SkuAlreadyExists");

        if (await _context.Products.AnyAsync(x => x.Slug == slug))
            throw new ProductOperationException("ProductSlugAlreadyExists");

        var now = DateTime.UtcNow;

        var product = new Product
        {
            CategoryId = dto.CategoryId,
            Name = name,
            Slug = slug,
            SKU = sku,
            Description = dto.Description?.Trim() ?? string.Empty,
            Price = dto.Price,
            IsActive = true,
            IsFeatured = dto.IsFeatured,
            DiscountPercentage = dto.DiscountPercentage,
            CreatedAtUtc = now,
            Inventory = new Inventory
            {
                QuantityAvailable = dto.StockQuantity,
                ReservedQuantity = 0,
                CreatedAtUtc = now
            }
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Slug = product.Slug,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = dto.StockQuantity,
            IsFeatured = product.IsFeatured,
            DiscountPercentage = product.DiscountPercentage
        };
    }

    public async Task<ProductDto?> GetByIdAsync(long id)
    {
        if (id <= 0)
            return null;

        return await _context.Products
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Slug = p.Slug,
                Description = p.Description,
                Price = p.Price,
                CategoryName = p.Category.Name,
                StockQuantity = p.Inventory != null ? p.Inventory.QuantityAvailable : 0,
                PrimaryImageUrl = p.ProductImages
                    .OrderBy(x => x.DisplayOrder)
                    .Select(x => x.ImageUrl)
                    .FirstOrDefault(),
                Images = p.ProductImages
                    .OrderBy(x => x.DisplayOrder)
                    .Select(x => new ProductImageDto
                    {
                        Id = x.Id,
                        ImageUrl = x.ImageUrl,
                        DisplayOrder = x.DisplayOrder
                    })
                    .ToList(),
                IsFeatured = p.IsFeatured,
                DiscountPercentage = p.DiscountPercentage
            })
            .FirstOrDefaultAsync();
    }
    public async Task<ProductDto?> UpdateAsync(
    long id,
    UpdateProductDto dto)
    {
        var product = await _context.Products
        .FirstOrDefaultAsync(x =>
            x.Id == id &&
            !x.IsDeleted);

        if (product is null)
            return null;

        product.Name = dto.Name;
        product.Slug = dto.Slug;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.UpdatedAtUtc = DateTime.UtcNow;
        product.IsFeatured = dto.IsFeatured;
        product.DiscountPercentage = dto.DiscountPercentage;

        await _context.SaveChangesAsync();

        return new ProductDto
        {
            Id = product.Id,    
            Name = product.Name,
            Slug = product.Slug,
            Description = product.Description,
            Price = product.Price,
            IsFeatured = product.IsFeatured,
        };

    }

    public async Task<bool> DeleteAsync(long id)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                !x.IsDeleted);

        if (product is null)
            return false;

        product.IsDeleted = true;
        product.DeletedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}