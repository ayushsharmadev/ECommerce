using ECommerce.Application.DTOs.Localization;
using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/languagekeys")]
public class LanguageKeysController : ControllerBase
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
    public async Task<IActionResult> Create(LanguageKeyDto dto)
    {
        return Ok(await _service.CreateAsync(dto));
    }
}