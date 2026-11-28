using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/translations")]
public class TranslationsController : ControllerBase
{
    private readonly ITranslationService _service;

    public TranslationsController(ITranslationService service)
    {
        _service = service;
    }

    [HttpGet("translate")]
    public async Task<IActionResult> Translate(string key, string cultureCode)
    {
        return Ok(await _service.TranslateAsync(key, cultureCode));
    }
}