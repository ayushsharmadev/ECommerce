namespace ECommerce.Application.DTOs.Localization;

public sealed class TranslationImportResultDto
{
    public int Imported { get; set; }
    public int Remaining { get; set; }
    public int TotalKeys { get; set; }
    public string? ErrorKey { get; set; }
}