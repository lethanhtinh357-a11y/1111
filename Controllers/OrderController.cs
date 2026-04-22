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
    [Authorize]
    public class OrderController : Controller
    {
        private readonly SupermarketContext _context;

        public OrderController(SupermarketContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? status, DateTime? from, DateTime? to, int page = 1)
        {
            ViewData["ActiveMenu"] = "Order";
            
            var query = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(o => o.Status == status);
            }

            if (from.HasValue)
            {
                var fromDate = from.Value.Date;
                query = query.Where(o => o.OrderDate >= fromDate);
            }

            if (to.HasValue)
            {
                var toDate = to.Value.Date.AddDays(1);
                query = query.Where(o => o.OrderDate < toDate);
            }

            query = query.OrderByDescending(o => o.OrderDate);

            ViewBag.Statuses = new[] { "Pending", "Completed", "Cancelled" };
            ViewBag.CurrentStatus = status;
            ViewBag.CurrentFrom = from?.ToString("yyyy-MM-dd");
            ViewBag.CurrentTo = to?.ToString("yyyy-MM-dd");

            var pagedOrders = await query.ToPagedListAsync(page, 15);
            return View(pagedOrders);
        }

        public async Task<IActionResult> Detail(int id)
        {
            ViewData["ActiveMenu"] = "Order";

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Include(o => o.Payments)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return Json(new { success = false, message = "Không tìm thấy đơn hàng" });

            if (order.Status == "Cancelled")
            {
                return Json(new { success = false, message = "Đơn hàng đã hủy không thể thay đổi trạng thái" });
            }

            order.Status = status;
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Cancel(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return Json(new { success = false, message = "Không tìm thấy đơn hàng" });

            if (order.Status == "Cancelled")
            {
                 return Json(new { success = false, message = "Đơn hàng đã được hủy từ trước" });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                order.Status = "Cancelled";

                foreach (var detail in order.OrderDetails)
                {
                    var product = await _context.Products.FindAsync(detail.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity += detail.Quantity;
                        
                        _context.InventoryLogs.Add(new InventoryLog
                        {
                            ProductId = product.ProductId,
                            ChangeQuantity = detail.Quantity,
                            LogType = "Adjust",
                            Note = $"Hoàn trả tồn kho do hủy đơn hàng #{order.OrderId}",
                            CreatedAt = DateTime.Now
                        });
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}
