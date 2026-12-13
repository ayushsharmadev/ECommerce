using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.DTOs.Admin
{

    public class AdminProductFilterDto
    {
        public string? Search { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
