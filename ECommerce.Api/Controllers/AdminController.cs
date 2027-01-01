using ECommerce.Application.DTOs.Admin;
using ECommerce.Application.DTOs.Orders;
using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _service;

    public AdminController(IAdminService service)
    {
        _service = service;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        return Ok(await _service.GetDashboardAsync());
    }

    [HttpGet("products")]
    public async Task<IActionResult> Products(
        [FromQuery] AdminProductFilterDto filter)
    {
        return Ok(await _service.GetProductsAsync(filter));
    }

    [HttpPost("products")]
    public async Task<IActionResult> CreateProduct(
        [FromBody] CreateProductDto dto)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        await _service.CreateProductAsync(dto);

        return Ok();
    }

    [HttpGet("products/{id:long}")]
    public async Task<IActionResult> GetProduct(long id)
    {
        var product = await _service.GetProductAsync(id);

        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [HttpPut("products/{id:long}")]
    public async Task<IActionResult> UpdateProduct(long id, [FromBody] CreateProductDto dto)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        try
        {
            await _service.UpdateProductAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { ErrorKey = "ProductNotFound" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { ErrorKey = ex.Message });
        }
        catch (InvalidOperationException ex) when (ex.Message == "SkuAlreadyExists")
        {
            return Conflict(new { ErrorKey = "SkuAlreadyExists" });
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { ErrorKey = "InventoryConcurrencyConflict" });
        }
    }

    [HttpDelete("products/{id:long}")]
    public async Task<IActionResult> DeleteProduct(long id)
    {
        await _service.DeleteProductAsync(id);

        return NoContent();
    }

    [HttpGet("translations")]
    public async Task<IActionResult> GetTranslations()
    {
        return Ok(await _service.GetTranslationsAsync());
    }

    [HttpGet("languagekeys")]
    public async Task<IActionResult> LanguageKeys()
    {
        return Ok(await _service.GetLanguageKeysAsync());
    }

    [HttpPost("languagekeys")]
    public async Task<IActionResult> CreateLanguageKey(
        [FromBody] CreateLanguageKeyDto dto)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        await _service.CreateLanguageKeyAsync(dto);

        return Ok();
    }

    [HttpGet("categories")]
    public async Task<IActionResult> Categories()
    {
        return Ok(await _service.GetCategoriesAsync());
    }

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory(
        [FromBody] CreateCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        await _service.CreateCategoryAsync(dto);

        return Ok();
    }

    [HttpGet("orders")]
    public async Task<IActionResult> Orders(
       [FromQuery] int page = 1,
       [FromQuery] int pageSize = 20)
    {
        return Ok(await _service.GetOrdersAsync(page, pageSize));
    }

    [HttpPut("orders/{id:long}/status")]
    public async Task<IActionResult> UpdateOrderStatus(long id, AdminUpdateOrderStatusDto dto)
    {
        await _service.UpdateOrderStatusAsync(id, dto.Status, dto.Reason);

        return NoContent();
    }

    [HttpGet("users")]
    public async Task<IActionResult> Users()
    {
        return Ok(await _service.GetUsersAsync());
    }

    [HttpPost("users/{id:long}/toggle-status")]
    public async Task<IActionResult> ToggleStatus(long id)
    {
        if (!long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentAdminId))
            return Unauthorized();

        var error = await _service.ToggleUserStatusAsync(id, currentAdminId);

        if (error == "UserNotFound")
            return NotFound(new { ErrorKey = error });

        if (error != null)
            return Conflict(new { ErrorKey = error });

        return NoContent();
    }

    [HttpPost("users/{id:long}/make-admin")]
    public async Task<IActionResult> MakeAdmin(long id)
    {
        if (!long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentAdminId))
            return Unauthorized();

        var error = await _service.ToggleAdminRoleAsync(id, currentAdminId);

        if (error == "UserNotFound")
            return NotFound(new { ErrorKey = error });

        if (error != null)
            return Conflict(new { ErrorKey = error });

        return NoContent();
    }

    [HttpGet("orders/{id}")]
    public async Task<IActionResult>GetOrderDetails(long id)
    {
        var order = await _service.GetOrderDetailsAsync(id);

        if (order == null)
            return NotFound();

        return Ok(order);
    }

    [HttpGet("translations/{id:long}")]
    public async Task<IActionResult> GetTranslation(long id)
    {
        var translation = await _service.GetTranslationByIdAsync(id);
        if (translation == null)
            return NotFound();
        return Ok(translation);
    }

    [HttpPost("translations")]
    public async Task<IActionResult> CreateTranslation([FromBody] SaveTranslationDto dto)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var error = await _service.CreateTranslationAsync(dto);
        if (error != null)
            return BadRequest(new { ErrorKey = error });

        return Ok();
    }

    [HttpPut("translations/{id:long}")]
    public async Task<IActionResult> UpdateTranslation(long id, [FromBody] SaveTranslationDto dto)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var error = await _service.UpdateTranslationAsync(id, dto);
        if (error == "TranslationNotFound")
            return NotFound(new { ErrorKey = error });
        if (error != null)
            return BadRequest(new { ErrorKey = error });

        return NoContent();
    }

    [HttpGet("translations/page")]
    public async Task<IActionResult> GetTranslationsPage(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 20,
    [FromQuery] string? search = null,
    [FromQuery] long? languageId = null)
    {
        var result = await _service.GetTranslationsPageAsync(page, pageSize, search, languageId);
        return Ok(result);
    }
}