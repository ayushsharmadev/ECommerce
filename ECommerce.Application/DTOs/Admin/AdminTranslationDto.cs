namespace ECommerce.Application.DTOs.Admin;

public class AdminTranslationDto
{
    public long Id { get; set; }

    public string LanguageName { get; set; } = "";

    public string KeyName { get; set; } = "";

    public string Value { get; set; } = "";
}