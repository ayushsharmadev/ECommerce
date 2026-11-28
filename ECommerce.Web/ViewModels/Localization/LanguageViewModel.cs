namespace ECommerce.Web.ViewModels.Localization;

public class LanguageViewModel
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string CultureCode { get; set; } = string.Empty;

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; }
}