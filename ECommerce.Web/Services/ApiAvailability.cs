using System.Text.Json;

namespace ECommerce.Web.Services;

public static class ApiAvailability
{
    public static bool IsUnavailable(Exception ex)
    {
        return ex is HttpRequestException ||
               ex is TaskCanceledException ||
               ex is JsonException;
    }
}