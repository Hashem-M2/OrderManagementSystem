using OrderManagementSystem.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.DTOs
{
    public class UpdateOrderStatusRequest
    {
        public OrderStatus Status { get; set; }
    }

}
