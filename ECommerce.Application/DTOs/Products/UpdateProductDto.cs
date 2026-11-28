using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.Products;

public class UpdateProductDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Slug { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(0.01, 99999999)]
    public decimal Price { get; set; }

    public bool IsFeatured { get; set; }

    public decimal DiscountPercentage { get; set; }
}