using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Repositories.Interfaces;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Repositories
{
  
        public class UserRepository : BaseRepository<User>, IUserRepository
        {
            public UserRepository(OrderManagementDbContext context) : base(context)
            {
            }
        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _dbSet
                .Include(u => u.Customer)
                .FirstOrDefaultAsync(u => u.Username == username);
        }


        public async Task<bool> UsernameExistsAsync(string username)
        {
            return await _dbSet.AnyAsync(u => u.Username == username);
        }

        public async Task<User?> GetUserWithCustomerAsync(int userId)
        {
            return await _dbSet
                .Include(u => u.Customer)
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }
    }

    
}
