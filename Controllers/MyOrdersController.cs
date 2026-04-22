using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;

namespace SupermarketManagement.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerScheme")]
    public class MyOrdersController : Controller
    {
        private readonly SupermarketContext _context;

        public MyOrdersController(SupermarketContext context)
        {
            _context = context;
        }

        private int GetCustomerId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private async Task LoadNavAsync()
        {
            ViewBag.NavCategories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
        }

        public async Task<IActionResult> Index(string? status)
        {
            await LoadNavAsync();
            var customerId = GetCustomerId();
            var query = _context.Orders.Where(o => o.CustomerId == customerId);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(o => o.Status == status);

            var orders = await query.OrderByDescending(o => o.OrderDate).ToListAsync();
            ViewBag.StatusFilter = status;
            return View(orders);
        }

        public async Task<IActionResult> Detail(int id)
        {
            await LoadNavAsync();
            var customerId = GetCustomerId();
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id && o.CustomerId == customerId);

            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var customerId = GetCustomerId();
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.OrderId == id && o.CustomerId == customerId);

            if (order == null) return NotFound();

            // Only allow cancel if Pending or PendingPayment
            if (order.Status != "Pending" && order.Status != "PendingPayment")
            {
                TempData["Error"] = "Không thể hủy đơn hàng ở trạng thái này.";
                return RedirectToAction("Detail", new { id });
            }

            // Restore stock
            foreach (var od in order.OrderDetails)
            {
                var product = await _context.Products.FindAsync(od.ProductId);
                if (product != null)
                {
                    product.StockQuantity += od.Quantity;
                    _context.InventoryLogs.Add(new InventoryLog
                    {
                        ProductId = od.ProductId,
                        ChangeQuantity = od.Quantity,
                        LogType = "Return",
                        Note = $"Hủy đơn hàng #{order.OrderId}",
                        CreatedAt = DateTime.Now
                    });
                }
            }

            order.Status = "Cancelled";
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã hủy đơn hàng #{order.OrderId}.";
            return RedirectToAction("Detail", new { id });
        }
    }
}
