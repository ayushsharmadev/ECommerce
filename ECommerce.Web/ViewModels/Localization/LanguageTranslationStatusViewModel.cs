namespace ECommerce.Web.ViewModels.Localization;

public sealed class LanguageTranslationStatusViewModel
{
    public long LanguageId { get; set; }
    public int TotalKeys { get; set; }
    public int MissingKeys { get; set; }
    public int TranslatedKeys { get; set; }
    public bool IsComplete { get; set; }
}