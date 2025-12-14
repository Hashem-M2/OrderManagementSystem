using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OrderManagementSystem.Repositories.Interfaces;
using OrderManagementSystem.Services;
using OrderManagementSystem.Services.Interfaces;
using OrderManagementSystem.Tests.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagementSystem.Tests.Services
{
    public class OrderServiceTests
    {
        private readonly OrderService _orderService;

        public OrderServiceTests()
        {
            var orderRepo = new Mock<IOrderRepository>();
            var productRepo = new Mock<IProductRepository>();
            var customerRepo = new Mock<ICustomerRepository>();
            var emailService = new Mock<IEmailService>();
            var invoiceRepo = new Mock<IInvoiceRepository>();
            var logger = new Mock<ILogger<OrderService>>();

            _orderService = new OrderService(
                orderRepo.Object,
                productRepo.Object,
                customerRepo.Object,
                emailService.Object,
                invoiceRepo.Object,
                logger.Object
            );
        }

        [Fact]
        public async Task ApplyDiscountsAsync_ShouldApply10Percent_WhenSubtotalOver200()
        {
            // Arrange
            decimal subtotal = 250m;

            // Act
            var result = await _orderService.ApplyDiscountsAsync(subtotal);

            // Assert
            result.Should().Be(225m);
        }

        [Fact]
        public async Task ApplyDiscountsAsync_ShouldApply5Percent_WhenSubtotalOver100()
        {
            // Arrange
            decimal subtotal = 150m;

            // Act
            var result = await _orderService.ApplyDiscountsAsync(subtotal);

            // Assert
            result.Should().Be(142.5m);
        }

        [Fact]
        public async Task ApplyDiscountsAsync_ShouldNotApplyDiscount_WhenSubtotal100OrLess()
        {
            // Arrange
            decimal subtotal = 80m;

            // Act
            var result = await _orderService.ApplyDiscountsAsync(subtotal);

            // Assert
            result.Should().Be(80m);
        }

    }
}
