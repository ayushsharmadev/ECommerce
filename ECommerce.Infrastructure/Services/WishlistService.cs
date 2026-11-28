using ECommerce.Application.DTOs.Wishlist;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public class WishlistService
    : IWishlistService
{
    private readonly ApplicationDbContext _context;

    public WishlistService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        long userId,
        long productId)
    {
        var exists =
            await _context.WishlistItems
                .AnyAsync(x =>
                    x.UserId == userId &&
                    x.ProductId == productId);

        if (exists)
            return;

        _context.WishlistItems.Add(
            new WishlistItem
            {
                UserId = userId,
                ProductId = productId,
                CreatedAtUtc = DateTime.UtcNow
            });

        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(
        long userId,
        long productId)
    {
        var item =
            await _context.WishlistItems
                .FirstOrDefaultAsync(x =>
                    x.UserId == userId &&
                    x.ProductId == productId);

        if (item == null)
            return;

        _context.WishlistItems.Remove(item);

        await _context.SaveChangesAsync();
    }

    public async Task<List<WishlistItemDto>>
        GetAsync(long userId)
    {
        return await _context.WishlistItems

            .Where(x => x.UserId == userId)

            .Select(x => new WishlistItemDto
            {
                ProductId = x.ProductId,

                ProductName =
                    x.Product.Name,

                Price =
                    x.Product.Price,

                ImageUrl =
                    x.Product.ProductImages
                    .OrderBy(i => i.DisplayOrder)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault()
            })
            .ToListAsync();
    }
}