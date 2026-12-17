namespace ECommerce.Application.DTOs.Admin;

public class TranslationEditorDto
{
    public long Id { get; set; }
    public long LanguageId { get; set; }
    public long LanguageKeyId { get; set; }
    public string Value { get; set; } = string.Empty;
}