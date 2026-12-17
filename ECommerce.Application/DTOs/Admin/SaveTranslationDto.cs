using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.Admin;

public class SaveTranslationDto
{
    [Range(1, long.MaxValue)]
    public long LanguageId { get; set; }

    [Range(1, long.MaxValue)]
    public long LanguageKeyId { get; set; }

    [Required]
    [MaxLength(4000)]
    public string Value { get; set; } = string.Empty;
}