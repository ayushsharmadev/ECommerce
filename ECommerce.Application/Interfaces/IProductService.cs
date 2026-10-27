using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces;

public interface IProductService
{
    Task<PagedResultDto<ProductDto>> GetAllAsync(
    PagedRequestDto request);

    Task<ProductDto> CreateAsync(CreateProductDto dto);

    Task<ProductDto?> GetByIdAsync(long id);
    Task<ProductDto?> UpdateAsync(long id, UpdateProductDto dto);

    Task<bool> DeleteAsync(long id);
}