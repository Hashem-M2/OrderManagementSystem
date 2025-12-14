using OrderManagementSystem.DTOs;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositories.Interfaces;
using OrderManagementSystem.Services.Interfaces;

namespace OrderManagementSystem.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(ICustomerRepository customerRepository, ILogger<CustomerService> logger)
        {
            _customerRepository = customerRepository;
            _logger = logger;
        }

        public async Task<Customer> CreateCustomerAsync(CreateCustomerRequest request)
        {
            if (await _customerRepository.GetByEmailAsync(request.Email) != null)
            {
                throw new ArgumentException("Email already registered");
            }

            var customer = new Customer
            {
                Name = request.Name,
                Email = request.Email
            };

            var createdCustomer = await _customerRepository.AddAsync(customer);
            _logger.LogInformation($"Customer {createdCustomer.Name} created with ID {createdCustomer.CustomerId}");
            return createdCustomer;
        }

        public async Task<IEnumerable<Order>> GetCustomerOrdersAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new KeyNotFoundException($"Customer {customerId} not found");
            }

            return await _customerRepository.GetCustomerOrdersAsync(customerId);
        }
    }
}
