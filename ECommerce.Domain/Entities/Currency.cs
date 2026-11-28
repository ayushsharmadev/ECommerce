using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class Currency : BaseEntity
{
    public string Name { get; set; }
        = string.Empty;

    public string Code { get; set; }
        = string.Empty;

    public string Symbol { get; set; }
        = string.Empty;

    public decimal ExchangeRate { get; set; }

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; }
}