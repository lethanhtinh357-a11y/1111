using SupermarketManagement.Models;

namespace SupermarketManagement.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        IQueryable<Product> GetWithIncludes();
    }
}

