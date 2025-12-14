using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagementSystem.Tests.Helpers
{
    public static class TestDbContextFactory
    {
        public static OrderManagementDbContext Create()
        {
            var options = new DbContextOptionsBuilder<OrderManagementDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new OrderManagementDbContext(options);
        }
    }
}
