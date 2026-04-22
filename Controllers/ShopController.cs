using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models.ViewModels;

namespace SupermarketManagement.Controllers
{
    public class ShopController : Controller
    {
        private readonly SupermarketContext _context;
        private const int PageSize = 12;

        public ShopController(SupermarketContext context)
        {
            _context = context;
        }

        private async Task LoadNavCategoriesAsync()
        {
            ViewBag.NavCategories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
        }

        public async Task<IActionResult> Index(int? categoryId, string? keyword, string? sort, int page = 1)
        {
            await LoadNavCategoriesAsync();

            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductDiscounts).ThenInclude(pd => pd.Discount)
                .Where(p => p.StockQuantity > 0)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId);

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(p => p.ProductName.Contains(keyword));

            query = sort switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "newest" => query.OrderByDescending(p => p.CreatedAt),
                _ => query.OrderBy(p => p.ProductName)
            };

            var total = await query.CountAsync();
            var products = await query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var vm = new ShopViewModel
            {
                Products = products,
                Categories = await _context.Categories.ToListAsync(),
                SelectedCategoryId = categoryId,
                SearchKeyword = keyword,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(total / (double)PageSize),
                Sort = sort
            };

            ViewBag.SearchKeyword = keyword;
            return View(vm);
        }

        public async Task<IActionResult> Detail(int id)
        {
            await LoadNavCategoriesAsync();

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductDiscounts).ThenInclude(pd => pd.Discount)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();

            // Related products (same category, exclude current)
            var related = await _context.Products
                .Include(p => p.ProductDiscounts).ThenInclude(pd => pd.Discount)
                .Where(p => p.CategoryId == product.CategoryId && p.ProductId != id && p.StockQuantity > 0)
                .Take(4)
                .ToListAsync();

            ViewBag.RelatedProducts = related;
            return View(product);
        }
    }
}
