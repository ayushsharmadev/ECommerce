using ECommerce.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Middleware;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation("Request cancelled. Path: {Path}", context.Request.Path);
        }
        catch (AuthOperationException ex)
        {
            if (context.Response.HasStarted)
                throw;

            var statusCode = ex.ErrorKey switch
            {
                "EmailAlreadyExists" => StatusCodes.Status409Conflict,
                "InvalidResetToken" => StatusCodes.Status400BadRequest,
                "UserNotFound" => StatusCodes.Status404NotFound,
                "EmailDeliveryUnavailable" => StatusCodes.Status503ServiceUnavailable,
                "PasswordResetConfigurationInvalid" => StatusCodes.Status503ServiceUnavailable,
                "UserRoleNotFound" => StatusCodes.Status500InternalServerError,
                _ => StatusCodes.Status400BadRequest
            };

            _logger.LogWarning("Authentication operation failed. ErrorKey: {ErrorKey}", ex.ErrorKey);

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(new { ErrorKey = ex.ErrorKey });
        }
        catch (CatalogOperationException ex)
        {
            if (context.Response.HasStarted)
                throw;

            var statusCode = ex.ErrorKey switch
            {
                "CategoryNotFound" => StatusCodes.Status404NotFound,
                "CategorySlugAlreadyExists" => StatusCodes.Status409Conflict,
                "CategoryHasChildren" => StatusCodes.Status409Conflict,
                "CategoryHasProducts" => StatusCodes.Status409Conflict,
                "CategoryHierarchyCycle" => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest
            };

            _logger.LogWarning("Catalog operation rejected. ErrorKey: {ErrorKey}", ex.ErrorKey);
            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(new { ErrorKey = ex.ErrorKey });
        }

        catch (ProductOperationException ex)
        {
            if (context.Response.HasStarted)
                throw;

            var statusCode = ex.ErrorKey switch
            {
                "ProductNotFound" => StatusCodes.Status404NotFound,
                "SkuAlreadyExists" => StatusCodes.Status409Conflict,
                "ProductSlugAlreadyExists" => StatusCodes.Status409Conflict,
                "InventoryConcurrencyConflict" => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest
            };

            _logger.LogWarning("Product operation rejected. ErrorKey: {ErrorKey}", ex.ErrorKey);
            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(new { ErrorKey = ex.ErrorKey });
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (context.Response.HasStarted)
                throw;

            _logger.LogWarning(ex, "Database concurrency conflict. Path: {Path}", context.Request.Path);
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status409Conflict;
            await context.Response.WriteAsJsonAsync(new { ErrorKey = "InventoryConcurrencyConflict" });
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception. Path: {Path}, TraceId: {TraceId}",
                context.Request.Path, context.TraceIdentifier);

            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                ErrorKey = "UnexpectedError",
                TraceId = context.TraceIdentifier
            });
        }

    }
}