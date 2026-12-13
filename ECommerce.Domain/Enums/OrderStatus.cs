using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Domain.Enums;

public enum OrderStatus
{
    Pending = 1,
    Processing = 2,
    Shipped = 3,
    Delivered = 4,
    Delayed = 5,
    Cancelled = 6,
    Refunded = 7,
}
