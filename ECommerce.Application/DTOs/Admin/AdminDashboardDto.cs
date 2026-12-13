namespace ECommerce.Application.DTOs.Admin;

public class AdminDashboardDto
{
    public int TotalProducts { get; set; }

    public int TotalCategories { get; set; }

    public int TotalUsers { get; set; }

    public int TotalOrders { get; set; }

    public decimal TotalRevenue { get; set; }

    public int FeaturedProducts { get; set; }

    public int LowStockProducts { get; set; }

    public int ActiveUsers { get; set; }

    public List<RecentOrderDto> RecentOrders { get; set; } = [];
}