using OrderManagementSystem.Models;

namespace OrderManagementSystem.Repositories.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<bool> CheckStockAsync(int productId, int quantity);
        Task UpdateStockAsync(int productId, int quantity);
        Task<IEnumerable<Product>> GetProductsInStockAsync();
        Task<Product?> GetProductWithOrdersAsync(int productId);
    }
}
