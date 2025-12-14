using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.DTOs
{
    public class OrderItemRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

}
