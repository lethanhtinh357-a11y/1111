using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Helpers;
using SupermarketManagement.Models;
using SupermarketManagement.Repositories;
using X.PagedList;

namespace SupermarketManagement.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IPagedList<Product>> GetPagedProductsAsync(string? search, int? categoryId, int page)
        {
            var query = _productRepository.GetWithIncludes();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.ProductName.Contains(search));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId);
            }

            query = query.OrderBy(p => p.ProductName);

            return await query.ToPagedListAsync(page, PaginationHelper.DefaultPageSize);
        }

        public Task<Product?> GetByIdAsync(int id) => _productRepository.GetByIdAsync(id);
    }
}

