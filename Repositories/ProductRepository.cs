using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;

namespace SupermarketManagement.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(SupermarketContext context) : base(context)
        {
        }

        public IQueryable<Product> GetWithIncludes()
        {
            return _dbSet
                .Include(p => p.Category)
                .Include(p => p.Supplier);
        }
    }
}

