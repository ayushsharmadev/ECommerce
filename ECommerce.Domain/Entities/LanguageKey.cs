using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class LanguageKey : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}