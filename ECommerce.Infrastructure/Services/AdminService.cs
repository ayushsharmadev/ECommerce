using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Admin;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ECommerce.Infrastructure.Services;

public class AdminService : IAdminService
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;

    private readonly ICategoryService _categoryService;

    public AdminService(ApplicationDbContext context, IEmailService emailService, ICategoryService categoryService)
    {
        _context = context;
        _emailService = emailService;
        _categoryService = categoryService;
    }

    public async Task<AdminDashboardDto> GetDashboardAsync()
    {
        return new AdminDashboardDto
        {
            TotalProducts = await _context.Products.CountAsync(x => !x.IsDeleted),
            TotalCategories = await _context.Categories.CountAsync(),
            TotalUsers = await _context.Users.CountAsync(),
            TotalOrders = await _context.Orders.CountAsync(),
            TotalRevenue = await _context.Orders.SumAsync(x => (decimal?)x.TotalAmount) ?? 0,
            FeaturedProducts = await _context.Products.CountAsync(x => x.IsFeatured),
            LowStockProducts = await _context.Inventories.CountAsync(x => x.QuantityAvailable < 10),
            ActiveUsers = await _context.Users.CountAsync(x => x.IsActive),
            RecentOrders = await _context.Orders.OrderByDescending(x => x.CreatedAtUtc).Take(5)
           .Select(x => new RecentOrderDto
           {
               Id = x.Id,
               CustomerEmail = x.User.Email,
               TotalAmount = x.TotalAmount,
               CreatedAtUtc = x.CreatedAtUtc
           })
           .ToListAsync()

        };
    }

    public async Task<ECommerce.Application.DTOs.Admin.PagedResultDto<AdminProductListDto>> GetProductsAsync(AdminProductFilterDto filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);

        var query = _context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            query = query.Where(x => x.Name.Contains(search));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Skip((int)Math.Min(((long)page - 1) * pageSize, int.MaxValue))
            .Take(pageSize)
            .Select(x => new AdminProductListDto
            {
                Id = x.Id,
                Name = x.Name,
                CategoryName = x.Category.Name,
                Price = x.Price,
                StockQuantity = x.Inventory != null ? x.Inventory.QuantityAvailable : 0,
                ImageUrl = x.ProductImages
                    .OrderBy(i => i.DisplayOrder)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault(),
                SKU = x.SKU,
                IsFeatured = x.IsFeatured
            })
            .ToListAsync();

        return new ECommerce.Application.DTOs.Admin.PagedResultDto<AdminProductListDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task CreateProductAsync(CreateProductDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var name = dto.Name?.Trim() ?? string.Empty;
        var sku = dto.SKU?.Trim().ToUpperInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name) || name.Length > 200)
            throw new ArgumentException("InvalidProductName");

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

        var skuExists = await _context.Products
            .AnyAsync(x => x.SKU == sku);

        if (skuExists)
            throw new ProductOperationException("SkuAlreadyExists");

        var slugBase = string.Join("-",
            name.ToLowerInvariant()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries));

        if (string.IsNullOrWhiteSpace(slugBase))
            throw new ArgumentException("InvalidProductSlug");

        var slug = slugBase;
        var suffix = 2;

        while (await _context.Products.AnyAsync(x => x.Slug == slug))
        {
            slug = $"{slugBase}-{suffix++}";
        }

        var now = DateTime.UtcNow;

        var product = new Product
        {
            Name = name,
            Description = dto.Description?.Trim() ?? string.Empty,
            Price = dto.Price,
            SKU = sku,
            CategoryId = dto.CategoryId,
            Slug = slug,
            DiscountPercentage = dto.DiscountPercentage,
            IsFeatured = dto.IsFeatured,
            IsActive = true,
            CreatedAtUtc = now,
            Inventory = new Inventory
            {
                QuantityAvailable = dto.StockQuantity,
                ReservedQuantity = 0,
                CreatedAtUtc = now
            }
        };

        if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
        {
            product.ProductImages.Add(new ProductImage
            {
                ImageUrl = dto.ImageUrl.Trim(),
                IsPrimary = true,
                DisplayOrder = 0,
                CreatedAtUtc = now
            });
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
    }

    public async Task<AdminProductListDto?> GetProductAsync(long id)
    {
        return await _context.Products
            .Where(x => x.Id == id)
           .Select(x => new AdminProductListDto
           {
               Id = x.Id,

               Name = x.Name,

               Description = x.Description,

               CategoryId = x.CategoryId,

               CategoryName = x.Category.Name,

               Price = x.Price,

               SKU = x.SKU,

               ImageUrl = x.ProductImages.Select(i => i.ImageUrl).FirstOrDefault(),

               DiscountPercentage = x.DiscountPercentage,

               IsFeatured = x.IsFeatured,

               StockQuantity = x.Inventory != null ? x.Inventory.QuantityAvailable : 0
           }).FirstOrDefaultAsync();
    }


    public async Task UpdateProductAsync(long id, CreateProductDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (id <= 0)
            throw new KeyNotFoundException("ProductNotFound");

        var name = dto.Name?.Trim() ?? string.Empty;
        var sku = dto.SKU?.Trim().ToUpperInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name) || name.Length > 200)
            throw new ArgumentException("InvalidProductName");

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

        var product = await _context.Products
            .Include(x => x.Inventory)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (product == null)
            throw new KeyNotFoundException("ProductNotFound");

        var skuExists = await _context.Products
            .AnyAsync(x => x.Id != id && x.SKU == sku);

        if (skuExists)
            throw new InvalidOperationException("SkuAlreadyExists");

        var now = DateTime.UtcNow;

        product.Name = name;
        product.Description = dto.Description?.Trim() ?? string.Empty;
        product.Price = dto.Price;
        product.SKU = sku;
        product.CategoryId = dto.CategoryId;
        product.DiscountPercentage = dto.DiscountPercentage;
        product.IsFeatured = dto.IsFeatured;
        product.UpdatedAtUtc = now;

        if (product.Inventory == null)
        {
            product.Inventory = new Inventory
            {
                ProductId = product.Id,
                QuantityAvailable = dto.StockQuantity,
                ReservedQuantity = 0,
                CreatedAtUtc = now
            };
        }
        else
        {
            product.Inventory.QuantityAvailable = dto.StockQuantity;
            product.Inventory.UpdatedAtUtc = now;
        }

        if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
        {
            var image = await _context.ProductImages
                .FirstOrDefaultAsync(x => x.ProductId == id && x.IsPrimary);

            if (image == null)
            {
                _context.ProductImages.Add(new ProductImage
                {
                    ProductId = id,
                    ImageUrl = dto.ImageUrl.Trim(),
                    IsPrimary = true,
                    DisplayOrder = 0,
                    CreatedAtUtc = now
                });
            }
            else
            {
                image.ImageUrl = dto.ImageUrl.Trim();
                image.UpdatedAtUtc = now;
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeleteProductAsync(long id)
    {
        if (id <= 0)
            return;

        var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);

        if (product == null)
            return;

        product.IsDeleted = true;
        product.DeletedAtUtc = DateTime.UtcNow;
        product.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task<List<AdminTranslationDto>> GetTranslationsAsync()
    {
        return await _context.Translations
            .Select(x => new AdminTranslationDto
            {
                Id = x.Id,
                LanguageName = x.Language.Name,
                KeyName = x.LanguageKey.Name,
                Value = x.Value
            }).ToListAsync();
    }

    public async Task<List<AdminLanguageKeyDto>> GetLanguageKeysAsync()
    {
        return await _context.LanguageKeys.Where(x => !x.IsDeleted).Select(x => new AdminLanguageKeyDto
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description
        })
            .ToListAsync();
    }

    public async Task CreateLanguageKeyAsync(CreateLanguageKeyDto dto)
    {
        var exists =
            await _context.LanguageKeys.AnyAsync(x => x.Name == dto.Name);

        if (exists)
            return;

        _context.LanguageKeys.Add(
            new LanguageKey
            {
                Name = dto.Name,
                Description = dto.Description
            });

        await _context.SaveChangesAsync();
    }

    public async Task<List<AdminCategoryDto>> GetCategoriesAsync()
    {
        return await _context.Categories
            .Where(x => !x.IsDeleted)
            .Select(x => new AdminCategoryDto
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug,
                IsActive = x.IsActive
            })
            .ToListAsync();
    }

    public async Task CreateCategoryAsync(CreateCategoryDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await _categoryService.CreateAsync(new ECommerce.Application.DTOs.Categories.CreateCategoryDto
        {
            Name = dto.Name,
            Slug = dto.Slug,
            IsActive = dto.IsActive
        });
    }

    public async Task<ECommerce.Application.DTOs.Admin.PagedResultDto<AdminOrderDto>> GetOrdersAsync(
     int page = 1,
     int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Orders.AsNoTracking();

        var totalCount = await query.CountAsync();

        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        page = Math.Min(page, Math.Max(1, totalPages));

        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AdminOrderDto
            {
                Id = x.Id,
                CustomerEmail = x.User.Email,
                TotalAmount = x.TotalAmount,
                CreatedAtUtc = x.CreatedAtUtc,
                Status = x.Status.ToString()
            })
            .ToListAsync();

        return new ECommerce.Application.DTOs.Admin.PagedResultDto<AdminOrderDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<List<AdminUserDto>> GetUsersAsync()
    {
        return await _context.Users
           .Select(x => new AdminUserDto
           {
               Id = x.Id,

               Email = x.Email,

               FirstName = x.FirstName,

               LastName = x.LastName,

               AddressCount = x.Addresses.Count(),

               OrderCount = _context.Orders.Count(o => o.UserId == x.Id),

               IsActive = x.IsActive,

               IsAdmin = x.UserRoles.Any(r => r.Role.Name == "Admin")
           })
            .OrderBy(x => x.Email).ToListAsync();
    }

    public async Task UpdateOrderStatusAsync(long orderId, string status, string? reason)
    {
        var order = await _context.Orders
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == orderId);

        if (order == null)
            return;

        order.Status = status;
        order.StatusReason = reason;

        if (status == "Delivered")
        {
            order.DeliveredAtUtc = DateTime.UtcNow;

            order.ExpectedDeliveryDate = null;
        }

        await _context.SaveChangesAsync();

        await _emailService.SendEmailAsync( order.User.Email,
    $"Order #{order.Id} Status Updated",
    $"Your order status is now {status}. Reason: {reason}");
    }


    public async Task<string?> ToggleUserStatusAsync(long targetUserId, long currentAdminId)
    {
        if (targetUserId <= 0 || currentAdminId <= 0)
            return "InvalidUser";

        if (targetUserId == currentAdminId)
            return "CannotChangeOwnStatus";

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var target = await _context.Users.FirstOrDefaultAsync(x => x.Id == targetUserId);
        if (target == null)
            return "UserNotFound";

        if (target.IsActive)
        {
            var isAdmin = await _context.UserRoles.AnyAsync(x =>
                x.UserId == targetUserId && x.Role.Name == "Admin");

            if (isAdmin)
            {
                var activeAdminCount = await _context.Users.CountAsync(x =>
                    x.IsActive && x.UserRoles.Any(r => r.Role.Name == "Admin"));

                if (activeAdminCount <= 1)
                    return "CannotDisableLastAdmin";
            }
        }

        target.IsActive = !target.IsActive;
        target.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return null;
    }

    public async Task<string?> ToggleAdminRoleAsync(long targetUserId, long currentAdminId)
    {
        if (targetUserId <= 0 || currentAdminId <= 0)
            return "InvalidUser";

        if (targetUserId == currentAdminId)
            return "CannotChangeOwnRole";

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var target = await _context.Users.FirstOrDefaultAsync(x => x.Id == targetUserId);
        if (target == null)
            return "UserNotFound";

        var adminRole = await _context.Roles.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name == "Admin");

        if (adminRole == null)
            return "AdminRoleNotFound";

        var mapping = await _context.UserRoles.FirstOrDefaultAsync(x =>
            x.UserId == targetUserId && x.RoleId == adminRole.Id);

        if (mapping == null)
        {
            if (!target.IsActive)
                return "CannotPromoteInactiveUser";

            _context.UserRoles.Add(new UserRole
            {
                UserId = targetUserId,
                RoleId = adminRole.Id
            });
        }
        else
        {
            var activeAdminCount = await _context.Users.CountAsync(x =>
                x.IsActive && x.UserRoles.Any(r => r.RoleId == adminRole.Id));

            if (activeAdminCount <= 1)
                return "CannotRemoveLastAdmin";

            _context.UserRoles.Remove(mapping);
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return null;
    }
    public async Task<AdminOrderDetailsDto?>GetOrderDetailsAsync(long orderId)
    {
        return await _context.Orders
            .Where(x => x.Id == orderId)
            .Select(x => new AdminOrderDetailsDto
            {
                Id = x.Id,

                CustomerEmail = x.User.Email,

                TotalAmount = x.TotalAmount,

                Status = x.Status,

                StatusReason = x.StatusReason,

                OrderDate = x.CreatedAtUtc,

                ExpectedDeliveryDate = x.Status == "Delivered" ? null : x.ExpectedDeliveryDate,

                ShippingAddress = x.ShippingAddress != null ? $"{x.ShippingAddress.AddressLine1}, {x.ShippingAddress.City}" : "N/A",

                Items = x.OrderItems
                    .Select(i => new AdminOrderItemDto
                    {
                        ProductName = i.Product.Name,

                        ImageUrl = i.Product.ProductImages.Select(p =>p.ImageUrl).FirstOrDefault(),

                        Quantity = i.Quantity,

                        UnitPrice = i.UnitPrice,

                        TotalPrice = i.Quantity * i.UnitPrice
                    }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<TranslationEditorDto?> GetTranslationByIdAsync(long id)
    {
        return await _context.Translations.AsNoTracking()
            .Where(x => x.Id == id && !x.IsDeleted)
            .Select(x => new TranslationEditorDto
            {
                Id = x.Id,
                LanguageId = x.LanguageId,
                LanguageKeyId = x.LanguageKeyId,
                Value = x.Value
            }).FirstOrDefaultAsync();
    }

    public async Task<string?> CreateTranslationAsync(SaveTranslationDto dto)
    {
        dto.Value = dto.Value?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(dto.Value))
            return "TranslationValueRequired";

        var languageExists = await _context.Languages
            .AnyAsync(x => x.Id == dto.LanguageId && !x.IsDeleted && x.IsActive);
        var keyExists = await _context.LanguageKeys
            .AnyAsync(x => x.Id == dto.LanguageKeyId && !x.IsDeleted);

        if (!languageExists || !keyExists)
            return "InvalidTranslationSelection";

        var existing = await _context.Translations
            .FirstOrDefaultAsync(x => x.LanguageId == dto.LanguageId && x.LanguageKeyId == dto.LanguageKeyId);

        if (existing != null)
        {
            if (!existing.IsDeleted)
                return "TranslationAlreadyExists";
            existing.Value = dto.Value;
            existing.IsDeleted = false;
        }
        else
        {
            _context.Translations.Add(new ECommerce.Domain.Entities.Translation
            {
                LanguageId = dto.LanguageId,
                LanguageKeyId = dto.LanguageKeyId,
                Value = dto.Value,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> UpdateTranslationAsync(long id, SaveTranslationDto dto)
    {
        dto.Value = dto.Value?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(dto.Value))
            return "TranslationValueRequired";

        var translation = await _context.Translations
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (translation == null)
            return "TranslationNotFound";

        var languageExists = await _context.Languages
            .AnyAsync(x => x.Id == dto.LanguageId && !x.IsDeleted && x.IsActive);
        var keyExists = await _context.LanguageKeys
            .AnyAsync(x => x.Id == dto.LanguageKeyId && !x.IsDeleted);

        if (!languageExists || !keyExists)
            return "InvalidTranslationSelection";

        var duplicate = await _context.Translations.AnyAsync(x =>
            x.Id != id && x.LanguageId == dto.LanguageId &&
            x.LanguageKeyId == dto.LanguageKeyId);

        if (duplicate)
            return "TranslationAlreadyExists";

        translation.LanguageId = dto.LanguageId;
        translation.LanguageKeyId = dto.LanguageKeyId;
        translation.Value = dto.Value;

        await _context.SaveChangesAsync();
        return null;
    }

    public async Task<TranslationPageDto> GetTranslationsPageAsync(int page, int pageSize, string? search, long? languageId)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 10, 50);
        search = search?.Trim();

        var query =
            from t in _context.Translations.AsNoTracking()
            join l in _context.Languages.AsNoTracking() on t.LanguageId equals l.Id
            join k in _context.LanguageKeys.AsNoTracking() on t.LanguageKeyId equals k.Id
            where !t.IsDeleted && !l.IsDeleted && !k.IsDeleted
            select new
            {
                t.Id,
                t.Value,
                LanguageId = l.Id,
                LanguageName = l.Name,
                KeyName = k.Name
            };

        if (languageId.HasValue && languageId.Value > 0)
            query = query.Where(x => x.LanguageId == languageId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x =>
                x.KeyName.Contains(search) ||
                x.Value.Contains(search) ||
                x.LanguageName.Contains(search));

        var total = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Min(page, totalPages);

        var items = await query
            .OrderBy(x => x.KeyName)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AdminTranslationDto
            {
                Id = x.Id,
                LanguageName = x.LanguageName,
                KeyName = x.KeyName,
                Value = x.Value
            })
            .ToListAsync();

        return new TranslationPageDto
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }
}