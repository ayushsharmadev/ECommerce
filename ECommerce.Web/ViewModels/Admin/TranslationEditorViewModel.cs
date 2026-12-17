using System.ComponentModel.DataAnnotations;
using ECommerce.Web.ViewModels.Localization;

namespace ECommerce.Web.ViewModels.Admin;

public class TranslationEditorViewModel
{
    public long Id { get; set; }

    [Range(1, long.MaxValue)]
    public long LanguageId { get; set; }

    [Range(1, long.MaxValue)]
    public long LanguageKeyId { get; set; }

    [Required]
    [MaxLength(4000)]
    public string Value { get; set; } = string.Empty;

    public List<LanguageViewModel> Languages { get; set; } = [];
    public List<AdminLanguageKeyViewModel> LanguageKeys { get; set; } = [];
}