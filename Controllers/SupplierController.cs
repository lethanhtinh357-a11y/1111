using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;

namespace SupermarketManagement.Controllers
{
    [Authorize]
    public class SupplierController : Controller
    {
        private readonly SupermarketContext _context;
        private readonly ILogger<SupplierController> _logger;

        public SupplierController(SupermarketContext context, ILogger<SupplierController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["ActiveMenu"] = "Supplier";
            var suppliers = await _context.Suppliers
                .OrderBy(s => s.SupplierName)
                .ToListAsync();
            return View(suppliers);
        }

        public IActionResult Create()
        {
            ViewData["ActiveMenu"] = "Supplier";
            return View(new Supplier());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Supplier model)
        {
            ViewData["ActiveMenu"] = "Supplier";
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                model.CreatedAt = DateTime.Now;
                _context.Suppliers.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm nhà cung cấp thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo nhà cung cấp");
                TempData["Error"] = "Đã xảy ra lỗi khi lưu nhà cung cấp.";
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewData["ActiveMenu"] = "Supplier";
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null) return NotFound();
            return View(supplier);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Supplier model)
        {
            ViewData["ActiveMenu"] = "Supplier";
            if (id != model.SupplierId) return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var supplier = await _context.Suppliers.FindAsync(id);
                if (supplier == null) return NotFound();

                supplier.SupplierName = model.SupplierName;
                supplier.ContactName = model.ContactName;
                supplier.Phone = model.Phone;
                supplier.Email = model.Email;
                supplier.Address = model.Address;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật nhà cung cấp thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật nhà cung cấp");
                TempData["Error"] = "Đã xảy ra lỗi khi lưu nhà cung cấp.";
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var supplier = await _context.Suppliers
                    .Include(s => s.Products)
                    .FirstOrDefaultAsync(s => s.SupplierId == id);
                if (supplier == null)
                {
                    return NotFound();
                }

                if (supplier.Products.Any())
                {
                    TempData["Error"] = "Không thể xóa nhà cung cấp vì đang có sản phẩm sử dụng.";
                }
                else
                {
                    _context.Suppliers.Remove(supplier);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Xóa nhà cung cấp thành công.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xóa nhà cung cấp");
                TempData["Error"] = "Đã xảy ra lỗi khi xóa nhà cung cấp.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

