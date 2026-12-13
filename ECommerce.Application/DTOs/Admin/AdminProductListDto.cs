using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.DTOs.Admin
{
    public class AdminProductListDto
    {
        public long Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsFeatured { get; set; }

        public string SKU { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public long CategoryId { get; set; }


        public decimal DiscountPercentage { get; set; }
    }
}
