using OrderManagementSystem.Models.Enums;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendOrderConfirmationAsync(string email, Order order);
        Task SendStatusUpdateAsync(string email, Order order, OrderStatus oldStatus);
    }
}
