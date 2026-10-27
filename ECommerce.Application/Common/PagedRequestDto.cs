using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Common
{
    public class PagedRequestDto
    {
        private const int MaxPageSize = 100;

        public int PageNumber { get; set; } = 1;

        private int _pageSize = 10;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize =
                value > MaxPageSize
                    ? MaxPageSize
                    : value;
        }

        public string? Search { get; set; }

        public string? SortBy { get; set; }

        public long? CategoryId { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

    }

}
