using OrderManagementSystem.Models.Enums;

namespace OrderManagementSystem.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Customer;
        public virtual Customer? Customer { get; set; }  
    }
}
