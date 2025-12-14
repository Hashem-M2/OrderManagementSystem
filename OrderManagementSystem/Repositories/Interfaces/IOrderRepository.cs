using OrderManagementSystem.Models;

namespace OrderManagementSystem.Repositories.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<Order?> GetOrderWithDetailsAsync(int orderId);
        Task<IEnumerable<Order>> GetAllOrdersWithDetailsAsync();
        Task<IEnumerable<Order>> GetCustomerOrdersAsync(int customerId);
        Task<Order?> GetOrderWithCustomerAsync(int orderId);
    }
}
