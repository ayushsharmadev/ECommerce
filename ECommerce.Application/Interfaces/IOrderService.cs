using ECommerce.Application.DTOs.Orders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderDto>> GetOrdersAsync(long userId);

        Task<OrderDto?> GetOrderByIdAsync(
            long userId,
            long orderId);

        Task<OrderDetailDto?> GetOrderDetailsAsync(
    long userId,
    long orderId);
    }
}
