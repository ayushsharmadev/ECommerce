using ECommerce.Application.DTOs.Wishlist;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces
{
    public interface IWishlistService
    {
        Task AddAsync(
            long userId,
            long productId);

        Task RemoveAsync(
            long userId,
            long productId);

        Task<List<WishlistItemDto>>
            GetAsync(long userId);
    }
}
