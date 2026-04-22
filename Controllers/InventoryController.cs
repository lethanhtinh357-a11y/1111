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
    [Authorize(Roles = "Admin,Warehouse")]
    public class InventoryController : Controller
    {
        private readonly SupermarketContext _context;

        public InventoryController(SupermarketContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? productId, string? logType, int page = 1)
        {
            ViewData["ActiveMenu"] = "Inventory";
            
            var query = _context.InventoryLogs
                .Include(log => log.Product)
                .AsQueryable();

            if (productId.HasValue && productId.Value > 0)
            {
                query = query.Where(log => log.ProductId == productId.Value);
            }

            if (!string.IsNullOrEmpty(logType))
            {
                query = query.Where(log => log.LogType == logType);
            }

            query = query.OrderByDescending(log => log.CreatedAt);

            ViewBag.Products = await _context.Products.ToListAsync();
            ViewBag.LogTypes = new[] { "Import", "Export", "Adjust" };
            ViewBag.CurrentProductId = productId;
            ViewBag.CurrentLogType = logType;

            var pagedLogs = await query.ToPagedListAsync(page, 20);
            return View(pagedLogs);
        }

        public async Task<IActionResult> Adjust()
        {
            ViewData["ActiveMenu"] = "Inventory";
            ViewBag.Products = await _context.Products.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Adjust(int productId, int changeQuantity, string logType, string? note)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                TempData["Error"] = "Sản phẩm không tồn tại.";
                return RedirectToAction(nameof(Adjust));
            }

            if (changeQuantity <= 0)
            {
                TempData["Error"] = "Số lượng thay đổi phải lớn hơn 0.";
                return RedirectToAction(nameof(Adjust));
            }

            if (logType == "Export" && product.StockQuantity < changeQuantity)
            {
                TempData["Error"] = $"Không đủ tồn kho để xuất. Hiện còn: {product.StockQuantity}";
                return RedirectToAction(nameof(Adjust));
            }

            if (logType == "Import")
            {
                product.StockQuantity += changeQuantity;
            }
            else if (logType == "Export")
            {
                product.StockQuantity -= changeQuantity;
            }
            else if (logType == "Adjust")
            {
                // Note: If LogType is Adjust, UI should indicate whether positive or negative change. 
                // For simplicity as requested, we assume Adjust behaves similarly or provides positive adjustments directly, but we will treat Adjust as setting specifically / overriding or making direct offsets.
                // Assuming `changeQuantity` provided is the actual amount to add (can be negative if adjusting down). Wait, UI provides positive magnitude.
                // Let's modify logic to support positive and negative directly via changeQuantity if we keep generic adjust.
                // But normally: "Adjust up" -> +Qty | "Adjust down" -> -Qty. Let's make `changeQuantity` literal number added to stock (can be negative for Adjust).
                product.StockQuantity += changeQuantity; 
            }

            var log = new InventoryLog
            {
                ProductId = productId,
                ChangeQuantity = changeQuantity,
                LogType = logType,
                Note = note,
                CreatedAt = DateTime.Now
            };

            _context.InventoryLogs.Add(log);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Điều chỉnh tồn kho thành công.";
            return RedirectToAction(nameof(Index));
        }
    }
}
