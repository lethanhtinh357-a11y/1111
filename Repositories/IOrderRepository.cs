using SupermarketManagement.Models;

namespace SupermarketManagement.Repositories
{
    public interface IOrderRepository : IRepository<Order>
    {
        IQueryable<Order> GetWithIncludes();
    }
}

