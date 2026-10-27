using System;
using System.Collections.Generic;
using System.Text;

using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class Inventory : BaseEntity
{
    public long ProductId { get; set; }

    public int QuantityAvailable { get; set; }

    public int ReservedQuantity { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Product Product { get; set; } = null!;
}
