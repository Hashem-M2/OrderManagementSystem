using OrderManagementSystem.Models.Enums;
using OrderManagementSystem.Models;
using OrderManagementSystem.Services.Interfaces;

namespace OrderManagementSystem.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;

        public EmailService(ILogger<EmailService> logger)
        {
            _logger = logger;
        }

        public async Task SendOrderConfirmationAsync(string email, Order order)
        {
            // Mock email sending as per requirements
            _logger.LogInformation($"Order confirmation email sent to {email} for Order #{order.OrderId}");
            await Task.CompletedTask;
        }

        public async Task SendStatusUpdateAsync(string email, Order order, OrderStatus oldStatus)
        {
            // Mock email sending as per requirements
            _logger.LogInformation($"Status update email sent to {email} for Order #{order.OrderId}: {oldStatus} -> {order.Status}");
            await Task.CompletedTask;
        }
    }
}
