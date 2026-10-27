using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.DTOs.Products;

public class ProductDto
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public decimal Price { get; set; }
}