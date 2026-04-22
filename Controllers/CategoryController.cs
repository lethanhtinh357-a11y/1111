using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;

namespace SupermarketManagement.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly SupermarketContext _context;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(SupermarketContext context, ILogger<CategoryController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["ActiveMenu"] = "Category";
            var categories = await _context.Categories
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
            return View(categories);
        }

        public IActionResult Create()
        {
            ViewData["ActiveMenu"] = "Category";
            return View(new Category());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category model)
        {
            ViewData["ActiveMenu"] = "Category";
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                model.CreatedAt = DateTime.Now;
                _context.Categories.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm danh mục thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo danh mục");
                TempData["Error"] = "Đã xảy ra lỗi khi lưu danh mục.";
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewData["ActiveMenu"] = "Category";
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category model)
        {
            ViewData["ActiveMenu"] = "Category";
            if (id != model.CategoryId) return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var category = await _context.Categories.FindAsync(id);
                if (category == null) return NotFound();

                category.CategoryName = model.CategoryName;
                category.Description = model.Description;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật danh mục thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật danh mục");
                TempData["Error"] = "Đã xảy ra lỗi khi lưu danh mục.";
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var category = await _context.Categories
                    .Include(c => c.Products)
                    .FirstOrDefaultAsync(c => c.CategoryId == id);
                if (category == null)
                {
                    return NotFound();
                }

                if (category.Products.Any())
                {
                    TempData["Error"] = "Không thể xóa danh mục vì đang có sản phẩm sử dụng.";
                }
                else
                {
                    _context.Categories.Remove(category);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Xóa danh mục thành công.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xóa danh mục");
                TempData["Error"] = "Đã xảy ra lỗi khi xóa danh mục.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

