using OrderManagementSystem.DTOs;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<Customer> CreateCustomerAsync(CreateCustomerRequest request);
        Task<IEnumerable<Order>> GetCustomerOrdersAsync(int customerId);
    }
}
