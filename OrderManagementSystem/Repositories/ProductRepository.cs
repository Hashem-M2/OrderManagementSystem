using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Repositories.Interfaces;
using OrderManagementSystem.Models;
using OrderManagementSystem.Data;

namespace OrderManagementSystem.Repositories
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(OrderManagementDbContext context) : base(context)
        {
        }

        public async Task<bool> CheckStockAsync(int productId, int quantity)
        {
            var product = await GetByIdAsync(productId);
            return product != null && product.Stock >= quantity;
        }

        public async Task UpdateStockAsync(int productId, int quantity)
        {
            var product = await GetByIdAsync(productId);
            if (product != null)
            {
                product.Stock += quantity;
                await UpdateAsync(product);
            }
        }

        public async Task<IEnumerable<Product>> GetProductsInStockAsync()
        {
            return await _dbSet
                .Where(p => p.Stock > 0)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Product?> GetProductWithOrdersAsync(int productId)
        {
            return await _dbSet
                .Include(p => p.OrderItems)
                    .ThenInclude(oi => oi.Order)
                .FirstOrDefaultAsync(p => p.ProductId == productId);
        }
    }
}
