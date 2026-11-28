using System.Security.Claims;
using ECommerce.Application.DTOs.Address;
using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/address")]
public class UserAddressController : ControllerBase
{
    private readonly IUserAddressService _service;

    public UserAddressController(
        IUserAddressService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var userId = long.Parse(
            User.FindFirstValue(
            ClaimTypes.NameIdentifier)!);

        return Ok(
            await _service.GetAddressesAsync(
                userId));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        UserAddressDto dto)
    {
        var userId = long.Parse(
            User.FindFirstValue(
            ClaimTypes.NameIdentifier)!);

        await _service.AddAddressAsync(
            userId,
            dto);

        return Ok();
    }

    [HttpPost("{id}/default")]
    public async Task<IActionResult>
    SetDefault(long id)
    {
        var userId = long.Parse(
            User.FindFirstValue(
            ClaimTypes.NameIdentifier)!);

        await _service.SetDefaultAddressAsync(
            userId,
            id);

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult>
    Delete(long id)
    {
        var userId = long.Parse(
            User.FindFirstValue(
            ClaimTypes.NameIdentifier)!);

        await _service.DeleteAddressAsync(
            userId,
            id);

        return NoContent();
    }
}