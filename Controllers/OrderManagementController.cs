using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SupermarketManagement.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class OrderManagementController : Controller
    {
        private readonly SupermarketContext _context;

        public OrderManagementController(SupermarketContext context)
        {
            _context = context;
        }

        // GET: OrderManagement
        public async Task<IActionResult> Index()
        {
            ViewData["ActiveMenu"] = "OrderManagement";
            
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
                
            return View(orders);
        }

        // POST: OrderManagement/CancelOrder
        [HttpPost]
        public async Task<IActionResult> CancelOrder(int orderId, string reason)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);

                if (order == null)
                {
                    return Json(new { success = false, message = "Không tìm tìm hóa" });
                }

                if (order.Status == "Cancelled")
                {
                    return Json(new { success = false, message = "Hóa này h" });
                }

                if (order.Status == "Refunded")
                {
                    return Json(new { success = false, message = "Hóa này hoàn tr" });
                }

                using var transaction = await _context.Database.BeginTransactionAsync();

                // Ho tr hàng vào kho
                foreach (var detail in order.OrderDetails)
                {
                    if (detail.Product != null)
                    {
                        detail.Product.StockQuantity += detail.Quantity;
                        
                        _context.InventoryLogs.Add(new InventoryLog
                        {
                            ProductId = detail.ProductId,
                            ChangeQuantity = detail.Quantity,
                            LogType = "Import",
                            Note = $"Ho tr hàng - Hóa #{orderId}",
                            CreatedAt = DateTime.Now
                        });
                    }
                }

                // Cp nhjnhng thái hóa
                order.Status = "Cancelled";
                order.CancellationReason = reason;
                order.CancelledAt = DateTime.Now;
                order.CancelledBy = User.Identity?.Name;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Json(new { success = true, message = "Hóa h thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lùi h" + ex.Message });
            }
        }

        // POST: OrderManagement/RefundOrder
        [HttpPost]
        public async Task<IActionResult> RefundOrder(int orderId, string reason, decimal refundAmount)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);

                if (order == null)
                {
                    return Json(new { success = false, message = "Không tìm tìm hóa" });
                }

                if (order.Status == "Cancelled")
                {
                    return Json(new { success = false, message = "Hóa này h" });
                }

                if (order.Status == "Refunded")
                {
                    return Json(new { success = false, message = "Hóa này hoàn tr" });
                }

                if (refundAmount > order.TotalAmount)
                {
                    return Json(new { success = false, message = "S tin hoàn tr không th l" });
                }

                using var transaction = await _context.Database.BeginTransactionAsync();

                // Ho tr hàng vào kho (n hoàn tr toàn b)
                if (refundAmount >= order.TotalAmount)
                {
                    foreach (var detail in order.OrderDetails)
                    {
                        if (detail.Product != null)
                        {
                            detail.Product.StockQuantity += detail.Quantity;
                            
                            _context.InventoryLogs.Add(new InventoryLog
                            {
                                ProductId = detail.ProductId,
                                ChangeQuantity = detail.Quantity,
                                LogType = "Import",
                                Note = $"Ho tr hàng - Hóa #{orderId}",
                                CreatedAt = DateTime.Now
                            });
                        }
                    }
                }

                // Cp nhjnhng thái hóa
                order.Status = "Refunded";
                order.RefundAmount = refundAmount;
                order.RefundReason = reason;
                order.RefundedAt = DateTime.Now;
                order.RefundedBy = User.Identity?.Name;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Json(new { success = true, message = "Hoàn tr thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lùi hoàn tr" + ex.Message });
            }
        }
    }
}
