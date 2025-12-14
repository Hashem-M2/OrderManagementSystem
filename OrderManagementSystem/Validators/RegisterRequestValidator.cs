using OrderManagementSystem.Models;
using FluentValidation; // Add this reference
using OrderManagementSystem.Repositories;
using OrderManagementSystem.Repositories.Interfaces; // Assuming your repositories are here

namespace OrderManagementSystem.Validators
{
    public class RegisterRequestValidator : AbstractValidator<User>
    {
        private readonly IUserRepository _userRepository;
        private readonly ICustomerRepository _customerRepository;

        public RegisterRequestValidator(
            IUserRepository userRepository,
            ICustomerRepository customerRepository)
        {
            _userRepository = userRepository;
            _customerRepository = customerRepository;

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required")
                .Length(3, 50).WithMessage("Username must be between 3 and 50 characters")
                .Matches(@"^[a-zA-Z0-9_]+$").WithMessage("Username can only contain letters, numbers, and underscores")
                .MustAsync(async (username, cancellation) =>
                    !await _userRepository.UsernameExistsAsync(username))
                .WithMessage("Username already exists");

            RuleFor(x => x.PasswordHash)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters")
                .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
                .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter")
                .Matches("[0-9]").WithMessage("Password must contain at least one number");

            RuleFor(x => x.Customer.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(100).WithMessage("Email cannot exceed 100 characters")
                .MustAsync(async (email, cancellation) =>
                    await _customerRepository.GetByEmailAsync(email) == null)
                .WithMessage("Email already registered");
        }
    }
}