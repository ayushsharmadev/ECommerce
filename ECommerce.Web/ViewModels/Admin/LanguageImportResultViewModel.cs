namespace ECommerce.Web.ViewModels.Admin;

public sealed class LanguageImportResultViewModel
{
    public int Imported { get; set; }
    public int Remaining { get; set; }
    public int TotalKeys { get; set; }
    public string? ErrorKey { get; set; }
}