using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;

namespace SupermarketManagement.Repositories
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(SupermarketContext context) : base(context)
        {
        }

        public IQueryable<Order> GetWithIncludes()
        {
            return _dbSet
                .Include(o => o.Customer)
                .Include(o => o.User);
        }
    }
}

