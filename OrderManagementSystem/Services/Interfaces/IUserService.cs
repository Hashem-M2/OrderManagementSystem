using OrderManagementSystem.DTOs;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Services.Interfaces
{
    public interface IUserService
    {
        Task<User> RegisterAsync(RegisterRequest request);
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<User?> GetUserByUsernameAsync(string username);
    }
}
