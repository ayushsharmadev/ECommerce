using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.Categories;

public class CreateCategoryDto
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Slug { get; set; } = string.Empty;

    public long? ParentCategoryId { get; set; }

    public bool IsActive { get; set; } = true;
}