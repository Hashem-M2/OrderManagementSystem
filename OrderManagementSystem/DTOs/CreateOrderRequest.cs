using OrderManagementSystem.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.DTOs
{
    public class CreateOrderRequest
    {
        public int CustomerId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public List<OrderItemRequest> OrderItems { get; set; } = new List<OrderItemRequest>();
    }

}
