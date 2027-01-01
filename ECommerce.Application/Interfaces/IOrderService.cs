using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Orders;

namespace ECommerce.Application.Interfaces;

public interface IOrderService
{
    Task<PagedResultDto<OrderDto>> GetOrdersAsync(
        long userId,
        int page = 1,
        int pageSize = 10);

    Task<OrderDto?> GetOrderByIdAsync(long userId, long orderId);

    Task<OrderDetailDto?> GetOrderDetailsAsync(long userId, long orderId);
}