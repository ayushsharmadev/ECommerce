namespace ECommerce.Application.DTOs.Admin;

public class TranslationPageDto
{
    public List<AdminTranslationDto> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}