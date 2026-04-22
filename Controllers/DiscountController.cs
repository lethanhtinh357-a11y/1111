using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace SupermarketManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DiscountController : Controller
    {
        private readonly SupermarketContext _context;

        public DiscountController(SupermarketContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            ViewData["ActiveMenu"] = "Discount";
            var discounts = await _context.Discounts
                .OrderByDescending(d => d.StartDate)
                .ToPagedListAsync(page, 15);
            return View(discounts);
        }

        public IActionResult Create()
        {
            ViewData["ActiveMenu"] = "Discount";
            return View(new Discount { StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(7) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Discount discount)
        {
            ViewData["ActiveMenu"] = "Discount";
            if (ModelState.IsValid)
            {
                if (discount.EndDate < discount.StartDate)
                {
                    ModelState.AddModelError("EndDate", "Ngày kết thúc phải lớn hơn ngày bắt đầu.");
                    return View(discount);
                }

                discount.CreatedAt = DateTime.Now;
                _context.Discounts.Add(discount);
                await _context.SaveChangesAsync();
                
                TempData["Success"] = "Thêm khuyến mãi thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(discount);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            ViewData["ActiveMenu"] = "Discount";
            if (id == null) return NotFound();

            var discount = await _context.Discounts.FindAsync(id);
            if (discount == null) return NotFound();

            return View(discount);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Discount discount)
        {
            ViewData["ActiveMenu"] = "Discount";
            if (id != discount.DiscountId) return NotFound();

            if (ModelState.IsValid)
            {
                if (discount.EndDate < discount.StartDate)
                {
                    ModelState.AddModelError("EndDate", "Ngày kết thúc phải lớn hơn ngày bắt đầu.");
                    return View(discount);
                }

                try
                {
                    var existingDiscount = await _context.Discounts.FindAsync(id);
                    if (existingDiscount != null)
                    {
                        existingDiscount.DiscountName = discount.DiscountName;
                        existingDiscount.DiscountPercent = discount.DiscountPercent;
                        existingDiscount.StartDate = discount.StartDate;
                        existingDiscount.EndDate = discount.EndDate;

                        _context.Update(existingDiscount);
                        await _context.SaveChangesAsync();
                        TempData["Success"] = "Cập nhật khuyến mãi thành công!";
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DiscountExists(discount.DiscountId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(discount);
        }

        // Returns products explicitly associated or not with this discount ID for assignments
        [HttpGet]
        public async Task<IActionResult> GetDiscountProducts(int id)
        {
            var discount = await _context.Discounts
                .Include(d => d.ProductDiscounts)
                .ThenInclude(pd => pd.Product)
                .FirstOrDefaultAsync(d => d.DiscountId == id);

            if (discount == null) return NotFound();

            var allProducts = await _context.Products.Select(p => new {
                p.ProductId,
                p.ProductName,
                IsAssigned = discount.ProductDiscounts.Any(pd => pd.ProductId == p.ProductId)
            }).ToListAsync();

            return Json(allProducts);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignProduct(int discountId, int productId)
        {
            var exists = await _context.ProductDiscounts.AnyAsync(pd => pd.DiscountId == discountId && pd.ProductId == productId);
            if (!exists)
            {
                _context.ProductDiscounts.Add(new ProductDiscount { DiscountId = discountId, ProductId = productId });
                await _context.SaveChangesAsync();
            }
            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveProduct(int discountId, int productId)
        {
            var pd = await _context.ProductDiscounts.FirstOrDefaultAsync(x => x.DiscountId == discountId && x.ProductId == productId);
            if (pd != null)
            {
                _context.ProductDiscounts.Remove(pd);
                await _context.SaveChangesAsync();
            }
            return Json(new { success = true });
        }

        private bool DiscountExists(int id) => _context.Discounts.Any(e => e.DiscountId == id);
    }
}
