using OrderManagementSystem.DTOs;
using OrderManagementSystem.Models.Enums;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(CreateOrderRequest request);
        Task<Order?> GetOrderByIdAsync(int orderId);
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task UpdateOrderStatusAsync(int orderId, OrderStatus status);
        Task<bool> ValidateOrderAsync(CreateOrderRequest request);
        Task<decimal> ApplyDiscountsAsync(decimal subtotal);
    }
}
