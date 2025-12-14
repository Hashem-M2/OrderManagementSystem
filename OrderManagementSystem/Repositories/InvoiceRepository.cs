using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Repositories.Interfaces;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Repositories
{
   
        public class InvoiceRepository : BaseRepository<Invoice>, IInvoiceRepository
        {
        protected readonly OrderManagementDbContext _dbContext;

        public InvoiceRepository(OrderManagementDbContext context) : base(context)
        {
            _dbContext = context;

        }


        public async Task<Invoice?> GetInvoiceByIdAsync(int invoiceId)
        {
            return await _dbSet
                .Include(i => i.Order)
                .FirstOrDefaultAsync(i => i.InvoiceId == invoiceId);
        }


        public async Task<IEnumerable<Invoice>> GetAllInvoicesWithOrdersAsync()
        {
            return await _dbSet
                .Include(i => i.Order)
                .OrderByDescending(i => i.InvoiceDate)
                .ToListAsync();
        }

    }

    
}
