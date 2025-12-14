using OrderManagementSystem.DTOs;
using OrderManagementSystem.Models.Enums;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositories.Interfaces;
using OrderManagementSystem.Services.Interfaces;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace OrderManagementSystem.Services
{
    
        public class UserService : IUserService
        {


            private readonly IUserRepository _userRepository;
            private readonly ICustomerRepository _customerRepository;
            private readonly IConfiguration _configuration;
            private readonly ILogger<UserService> _logger;

            public UserService(
                IUserRepository userRepository,
                ICustomerRepository customerRepository,
                IConfiguration configuration,
                ILogger<UserService> logger)
            {
                _userRepository = userRepository;
                _customerRepository = customerRepository;
                _configuration = configuration;
                _logger = logger;
            }

            public async Task<User> RegisterAsync(RegisterRequest request)
            {
                // username exists?
                if (await _userRepository.UsernameExistsAsync(request.Username))
                    throw new ArgumentException("Username already exists");

            

                // Create USER first
                var user = new User
                {
                    Username = request.Username,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    Role = UserRole.Customer // default registration = Customer
                };

                var createdUser = await _userRepository.AddAsync(user);

                // Create CUSTOMER ONLY IF ROLE = CUSTOMER
                if (createdUser.Role == UserRole.Customer)
                {
                    var customer = new Customer
                    {
                        Name = request.Username,
                        Email = request.Email,
                        UserId = createdUser.UserId
                    };

                    await _customerRepository.AddAsync(customer);
                }

                _logger.LogInformation($"User {request.Username} registered successfully");

                return createdUser;
            }

            public async Task<LoginResponse> LoginAsync(LoginRequest request)
            {
                var user = await _userRepository.GetByUsernameAsync(request.Username);
                if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                    throw new UnauthorizedAccessException("Invalid username or password");

                var token = GenerateJwtToken(user);

                _logger.LogInformation($"User {request.Username} logged in successfully");

                return new LoginResponse
                {
                    Token = token,
                    Username = user.Username,
                    Role = user.Role
                };
            }

            private string GenerateJwtToken(User user)
            {
                var jwtSettings = _configuration.GetSection("Jwt");
                var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]
                    ?? throw new InvalidOperationException("JWT Key not configured"));

                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
new Claim(ClaimTypes.Role, user.Role.ToString()),
                    new Claim("CustomerId", user.Customer?.CustomerId.ToString() ?? "")
                };

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddHours(3),
                    Issuer = jwtSettings["Issuer"],
                    Audience = jwtSettings["Audience"],
                    SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
            }

            public async Task<User?> GetUserByUsernameAsync(string username)
            {
                return await _userRepository.GetByUsernameAsync(username);
            }
        
    }
    



}
