namespace ECommerce.Web.ViewModels.Admin;

public class AdminTranslationViewModel
{
    public long Id { get; set; }

    public string LanguageName { get; set; } = string.Empty;

    public string KeyName { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;
}