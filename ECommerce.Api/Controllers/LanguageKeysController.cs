using ECommerce.Application.DTOs.Localization;
using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/languagekeys")]
[Authorize(Roles = "Admin")]
public sealed class LanguageKeysController : ControllerBase
{
    private readonly ILanguageKeyService _service;

    public LanguageKeysController(ILanguageKeyService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LanguageKeyDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return Ok(result);
    }
}