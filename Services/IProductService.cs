using SupermarketManagement.Models;
using X.PagedList;

namespace SupermarketManagement.Services
{
    public interface IProductService
    {
        Task<IPagedList<Product>> GetPagedProductsAsync(string? search, int? categoryId, int page);
        Task<Product?> GetByIdAsync(int id);
    }
}

