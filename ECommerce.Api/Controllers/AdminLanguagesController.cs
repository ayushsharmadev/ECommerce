using ECommerce.Application.DTOs.Localization;
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/admin/languages")]
[Authorize(Roles = "Admin")]
public class AdminLanguagesController : ControllerBase
{
    private readonly ILanguageService _service;
    private readonly IGoogleTranslateImportService _importService;

    public AdminLanguagesController(ILanguageService service,   IGoogleTranslateImportService importService)
    {
        _service = service;
        _importService = importService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LanguageDto dto)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        try
        {
            var result = await _service.CreateAsync(dto);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { ErrorKey = ex.Message });
        }
        catch (InvalidOperationException ex) when (ex.Message == "LanguageAlreadyExists")
        {
            return Conflict(new { ErrorKey = "LanguageAlreadyExists" });
        }
    }

    [HttpPost("{id:long}/status")]
    public async Task<IActionResult> SetStatus(long id, [FromBody] LanguageStatusRequest request)
    {
        var error = await _service.SetStatusAsync(id, request.IsActive);

        if (error == "LanguageNotFound")
            return NotFound(new { ErrorKey = error });

        if (error != null)
            return BadRequest(new { ErrorKey = error });

        return NoContent();
    }

    [HttpPost("{id:long}/translate-missing")]
    public async Task<IActionResult> TranslateMissing(long id, CancellationToken cancellationToken)
    {
        var result = await _importService.ImportMissingAsync(id, cancellationToken);

        if (result.ErrorKey != null)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("{id:long}/translation-status")]
    public async Task<IActionResult> GetTranslationStatus(
    long id,
    [FromServices] ApplicationDbContext context,
    CancellationToken cancellationToken)
    {
        var languageExists = await context.Languages
            .AsNoTracking()
            .AnyAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);

        if (!languageExists)
            return NotFound(new { ErrorKey = "LanguageNotFound" });

        var totalKeys = await context.LanguageKeys
            .AsNoTracking()
            .CountAsync(x => !x.IsDeleted, cancellationToken);

        var missingKeys = await context.LanguageKeys
            .AsNoTracking()
            .Where(k => !k.IsDeleted)
            .CountAsync(k => !context.Translations.Any(t =>
                t.LanguageId == id &&
                t.LanguageKeyId == k.Id &&
                !t.IsDeleted &&
                t.Value != null &&
                t.Value.Trim() != ""),
                cancellationToken);

        return Ok(new
        {
            LanguageId = id,
            TotalKeys = totalKeys,
            MissingKeys = missingKeys,
            TranslatedKeys = totalKeys - missingKeys,
            IsComplete = missingKeys == 0
        });
    }
}

public sealed class LanguageStatusRequest
{
    public bool IsActive { get; set; }
}