using System;
using System.Collections.Generic;
using System.Text;

using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class Payment : BaseEntity
{
    public long OrderId { get; set; }

    public decimal Amount { get; set; }

    public string Status { get; set; } = string.Empty;

    public string ProviderReference { get; set; } = string.Empty;

    public Order Order { get; set; } = null!;
}
