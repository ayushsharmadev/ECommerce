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

    public async Task<PagedResultDto<ProductDto>> GetAllAsync(
       PagedRequestDto request)
    {
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(x =>
                x.Name.Contains(request.Search) ||
                x.Slug.Contains(request.Search));
        }

        if (request.CategoryId.HasValue)
        {
            query = query.Where(x =>
                x.CategoryId == request.CategoryId.Value);
        }

        if (request.MinPrice.HasValue)
        {
            query = query.Where(x =>
                x.Price >= request.MinPrice.Value);
        }

        if (request.MaxPrice.HasValue)
        {
            query = query.Where(x =>
                x.Price <= request.MaxPrice.Value);
        }

        query = request.SortBy?.ToLower() switch
        {
            "name" => query.OrderBy(x => x.Name),
            "price" => query.OrderBy(x => x.Price),
            _ => query.OrderBy(x => x.Id)
        };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((request.PageNumber - 1)
                  * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new ProductDto
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug,
                Price = x.Price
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
        var product = new Product
        {
            CategoryId = dto.CategoryId,
            Name = dto.Name,
            Slug = dto.Slug,
            Description = dto.Description,
            Price = dto.Price,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Slug = product.Slug,
            Price = product.Price
        };
    }

    public async Task<ProductDto?> GetByIdAsync(long id)
    {
        return await _context.Products
             .Select(p => new ProductDto
             {
                 Id = p.Id,
                 Name = p.Name,
                 Slug = p.Slug,
                 Price = p.Price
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

        await _context.SaveChangesAsync();

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Slug = product.Slug,
            Price = product.Price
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