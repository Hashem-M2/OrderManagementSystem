using OrderManagementSystem.Models.Enums;

namespace OrderManagementSystem.DTOs
{
    public class LoginResponse
    {
        public string Token { get; set; } = null!;
        public string Username { get; set; } = null!;
        public UserRole Role { get; set; }
    }

}
