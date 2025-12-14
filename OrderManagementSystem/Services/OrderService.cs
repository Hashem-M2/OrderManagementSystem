using OrderManagementSystem.DTOs;
using OrderManagementSystem.Models.Enums;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositories.Interfaces;
using OrderManagementSystem.Services.Interfaces;
using System;
using OrderManagementSystem.Data;

namespace OrderManagementSystem.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IEmailService _emailService;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly ILogger<OrderService> _logger;

        public OrderService(
            IOrderRepository orderRepository,
            IProductRepository productRepository,
            ICustomerRepository customerRepository,
            IEmailService emailService,
            IInvoiceRepository invoiceRepository,
            ILogger<OrderService> logger)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _customerRepository = customerRepository;
            _invoiceRepository = invoiceRepository;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<Order> CreateOrderAsync(CreateOrderRequest request)
        {
            try
            {
                if (!await ValidateOrderAsync(request))
                {
                    throw new InvalidOperationException("Order validation failed");
                }

                var customer = await _customerRepository.GetByIdAsync(request.CustomerId)
                    ?? throw new KeyNotFoundException($"Customer with ID {request.CustomerId} not found");

                var order = new Order
                {
                    CustomerId = request.CustomerId,
                    PaymentMethod = request.PaymentMethod,
                    Status = OrderStatus.Pending,
                    OrderDate = DateTime.UtcNow,
                    OrderItems = new List<OrderItem>()
                };

                decimal subtotal = 0;
                foreach (var item in request.OrderItems)
                {
                    var product = await _productRepository.GetByIdAsync(item.ProductId);
                    if (product == null) continue;

                    var orderItem = new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        Discount = 0
                    };

                    subtotal += item.Quantity * product.Price;
                    order.OrderItems.Add(orderItem);

                    product.Stock -= item.Quantity;
                    await _productRepository.UpdateAsync(product);
                }

                // Apply tiered discounts as per requirements
                order.TotalAmount = await ApplyDiscountsAsync(subtotal);
                var createdOrder = await _orderRepository.AddAsync(order);
                await GenerateInvoiceAsync(createdOrder);
                _logger.LogInformation($"Order {createdOrder.OrderId} created successfully");
                return createdOrder;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order");
                throw;
            }
        }

        private async Task GenerateInvoiceAsync(Order order)
        {
            var invoice = new Invoice
            {
                OrderId = order.OrderId,
                InvoiceDate = DateTime.UtcNow,
                TotalAmount = order.TotalAmount
            };

            await _invoiceRepository.AddAsync(invoice);
            _logger.LogInformation($"Invoice generated for Order {order.OrderId}");
        }

        public async Task<bool> ValidateOrderAsync(CreateOrderRequest request)
        {
            if (request.OrderItems == null || !request.OrderItems.Any())
            {
                _logger.LogWarning("Order validation failed: No order items");
                return false;
            }

            // Check stock sufficiency for each product as per requirements
            foreach (var item in request.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product == null || product.Stock < item.Quantity)
                {
                    _logger.LogWarning($"Order validation failed: Insufficient stock for product {item.ProductId}");
                    return false;
                }
            }

            return true;
        }

        public async Task<decimal> ApplyDiscountsAsync(decimal subtotal)
        {
            // Apply tiered discounts exactly as per requirements
            if (subtotal > 200)
            {
                return subtotal * 0.90m; // 10% off for orders over $200
            }
            else if (subtotal > 100)
            {
                return subtotal * 0.95m; // 5% off for orders over $100
            }
            return subtotal;
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            return await _orderRepository.GetByIdAsync(orderId);
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _orderRepository.GetAllAsync();
        }

        public async Task UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order {orderId} not found");
            }

            var oldStatus = order.Status;
            order.Status = status;
            await _orderRepository.UpdateAsync(order);

            // Get customer for email notification
            var customer = await _customerRepository.GetByIdAsync(order.CustomerId);
            if (customer != null)
            {
                await _emailService.SendStatusUpdateAsync(customer.Email, order, oldStatus);
            }

            _logger.LogInformation($"Order {orderId} status updated from {oldStatus} to {status}");
        }
    }
}
