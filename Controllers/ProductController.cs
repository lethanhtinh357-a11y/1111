
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;
using SupermarketManagement.Models.ViewModels;
using SupermarketManagement.Services;

namespace SupermarketManagement.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly SupermarketContext _context;
        private readonly IProductService _productService;
        private readonly ICloudinaryService _cloudinary;

        public ProductController(SupermarketContext context, IProductService productService, ICloudinaryService cloudinary)
        {
            _context = context;
            _productService = productService;
            _cloudinary = cloudinary;
        }

        public async Task<IActionResult> Index(string? search, int? categoryId, int page = 1)
        {
            ViewData["ActiveMenu"] = "Product";
            ViewBag.Categories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();

            var products = await _productService.GetPagedProductsAsync(search, categoryId, page);
            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            return View(products);
        }

        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create()
        {
            ViewData["ActiveMenu"] = "Product";
            await LoadLookupsAsync();
            return View(new ProductViewModel());
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel model, IFormFile? imageFile)
        {
            ViewData["ActiveMenu"] = "Product";
            await LoadLookupsAsync();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var product = new Product
                {
                    ProductName = model.ProductName,
                    Barcode = model.Barcode,
                    CategoryId = model.CategoryId,
                    SupplierId = model.SupplierId,
                    Price = model.Price,
                    CostPrice = model.CostPrice,
                    StockQuantity = model.StockQuantity,
                    Description = model.Description,
                    CreatedAt = DateTime.Now
                };

                if (imageFile != null && imageFile.Length > 0)
                {
                    var imageUrl = await _cloudinary.UploadImageAsync(imageFile);
                    if (imageUrl == null)
                    {
                        ModelState.AddModelError(string.Empty, "Ảnh không hợp lệ (chỉ hỗ trợ jpg, jpeg, png, webp, tối đa 2MB).");
                        return View(model);
                    }
                    product.ImageUrl = imageUrl;
                }

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                if (product.StockQuantity > 0)
                {
                    _context.InventoryLogs.Add(new InventoryLog
                    {
                        ProductId = product.ProductId,
                        ChangeQuantity = product.StockQuantity,
                        LogType = "Import",
                        Note = "Tạo sản phẩm mới",
                        CreatedAt = DateTime.Now
                    });
                    await _context.SaveChangesAsync();
                }
                TempData["Success"] = "Thêm sản phẩm thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["Error"] = "Đã xảy ra lỗi khi lưu sản phẩm.";
                return View(model);
            }
        }

        [Authorize]
        public async Task<IActionResult> Detail(int id)
        {
            ViewData["ActiveMenu"] = "Product";
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null) return NotFound();

            var logs = await _context.InventoryLogs
                .Where(l => l.ProductId == id)
                .OrderByDescending(l => l.CreatedAt)
                .Take(20)
                .ToListAsync();

            ViewBag.InventoryLogs = logs;
            return View(product);
        }

        // POST: Product/ToggleVisibility/5
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> ToggleVisibility(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return Json(new { success = false, message = "Không tìm tìm sản phẩm" });
            }

            product.IsVisibleOnline = !product.IsVisibleOnline;
            await _context.SaveChangesAsync();

            return Json(new { 
                success = true, 
                message = product.IsVisibleOnline ? "Sản phẩm hiện trên web" : "Sản phẩm không hiện trên web",
                isVisible = product.IsVisibleOnline
            });
        }

        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Edit(int id)
        {
            ViewData["ActiveMenu"] = "Product";
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            await LoadLookupsAsync();

            var vm = new ProductViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Barcode = product.Barcode,
                CategoryId = product.CategoryId,
                SupplierId = product.SupplierId,
                Price = product.Price,
                CostPrice = product.CostPrice,
                StockQuantity = product.StockQuantity,
                Description = product.Description,
                ExistingImageUrl = product.ImageUrl
            };

            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductViewModel model, IFormFile? imageFile)
        {
            ViewData["ActiveMenu"] = "Product";
            await LoadLookupsAsync();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var product = await _context.Products.FindAsync(model.ProductId);
            if (product == null) return NotFound();

            try
            {
                product.ProductName = model.ProductName;
                product.Barcode = model.Barcode;
                product.CategoryId = model.CategoryId;
                product.SupplierId = model.SupplierId;
                product.Price = model.Price;
                product.CostPrice = model.CostPrice;
                product.Description = model.Description;

                if (imageFile != null && imageFile.Length > 0)
                {
                    var imageUrl = await _cloudinary.UploadImageAsync(imageFile);
                    if (imageUrl == null)
                    {
                        ModelState.AddModelError(string.Empty, "Ảnh không hợp lệ (chỉ hỗ trợ jpg, jpeg, png, webp, tối đa 2MB).");
                        return View(model);
                    }
                    product.ImageUrl = imageUrl;
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật sản phẩm thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                TempData["Error"] = "Đã xảy ra lỗi khi lưu sản phẩm.";
                return View(model);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .Include(p => p.OrderDetails)
                .FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            if (product.OrderDetails.Any())
            {
                return Json(new { success = false, message = "Không thể xóa sản phẩm đã có trong đơn hàng." });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        private async Task LoadLookupsAsync()
        {
            ViewBag.Categories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
            ViewBag.Suppliers = await _context.Suppliers.OrderBy(s => s.SupplierName).ToListAsync();
        }
    }
}
