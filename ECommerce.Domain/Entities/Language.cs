using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class Language : BaseEntity
{
    public string Name { get; set; }
        = string.Empty;

    public string CultureCode { get; set; }
        = string.Empty;

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; }
}