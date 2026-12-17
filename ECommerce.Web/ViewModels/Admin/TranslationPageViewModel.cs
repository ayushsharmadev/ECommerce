using ECommerce.Web.ViewModels.Localization;

namespace ECommerce.Web.ViewModels.Admin;

public class TranslationPageViewModel
{
    public List<AdminTranslationViewModel> Items { get; set; } = [];
    public List<LanguageViewModel> Languages { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public long? LanguageId { get; set; }
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)Math.Max(1, PageSize)));
}