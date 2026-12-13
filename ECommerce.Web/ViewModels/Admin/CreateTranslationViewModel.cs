namespace ECommerce.Web.ViewModels.Admin;

public class CreateTranslationViewModel
{
    public long LanguageId { get; set; }

    public long LanguageKeyId { get; set; }

    public string Value { get; set; } = string.Empty;
}