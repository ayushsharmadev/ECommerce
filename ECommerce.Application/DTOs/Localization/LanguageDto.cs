namespace ECommerce.Application.DTOs.Localization;

public class LanguageDto
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string CultureCode { get; set; } = string.Empty;

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; }
}