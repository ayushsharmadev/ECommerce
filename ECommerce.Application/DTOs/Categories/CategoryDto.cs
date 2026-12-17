namespace ECommerce.Application.DTOs.Categories;

public class CategoryDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public long? ParentCategoryId { get; set; }
    public bool IsActive { get; set; }
}