using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Common;

public class PagedResultDto<T>
{
    public List<T> Items { get; set; } = [];

    public int TotalCount { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }
}
