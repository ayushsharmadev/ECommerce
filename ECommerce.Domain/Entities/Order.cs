using System;
using System.Collections.Generic;
using System.Text;

using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class Order : BaseEntity
{
    public long UserId { get; set; }

    public string Status { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public User User { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; }
        = new List<OrderItem>();

    public long? ShippingAddressId { get; set; }

    public UserAddress? ShippingAddress { get; set; }

    public string? StatusReason { get; set; }

    public DateTime? StatusUpdatedAtUtc { get; set; }

    public DateTime? ExpectedDeliveryDate { get; set; }

    public DateTime? DeliveredAtUtc { get; set; }

}
