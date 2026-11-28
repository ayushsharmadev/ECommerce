using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.DTOs.Wishlist
{
    public class WishlistItemDto
    {
        public long ProductId { get; set; }

        public string ProductName { get; set; }
            = string.Empty;

        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }
    }
}
