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
    public class SupplierDetailController : Controller
    {
        private readonly SupermarketContext _context;

        public SupplierDetailController(SupermarketContext context)
        {
            _context = context;
        }

        // GET: SupplierDetail/Details/5
        public async Task<IActionResult> Details(int id)
        {
            ViewData["ActiveMenu"] = "Supplier";
            
            var supplier = await _context.Suppliers
                .Include(s => s.PurchaseOrders)
                    .ThenInclude(po => po.Details)
                .Include(s => s.Payments)
                    .ThenInclude(p => p.PurchaseOrder)
                .Include(s => s.Payments)
                    .ThenInclude(p => p.CreatedByUser)
                .FirstOrDefaultAsync(s => s.SupplierId == id);

            if (supplier == null)
            {
                return NotFound();
            }

            // Calculate debt summary
            var totalDebt = supplier.PurchaseOrders
                .Where(po => po.Status == "Approved")
                .Sum(po => po.TotalAmount);
            
            var totalPaid = supplier.Payments.Sum(p => p.PaymentAmount);
            
            supplier.TotalDebt = totalDebt;
            supplier.TotalPaid = totalPaid;

            // Get order details with payment status
            var orderDetails = supplier.PurchaseOrders
                .Where(po => po.Status == "Approved")
                .Select(po => new
                {
                    po.Id,
                    po.Code,
                    po.CreatedAt,
                    po.TotalAmount,
                    PaidAmount = supplier.Payments
                        .Where(p => p.PurchaseOrderId == po.Id)
                        .Sum(p => p.PaymentAmount),
                    RemainingAmount = po.TotalAmount - supplier.Payments
                        .Where(p => p.PurchaseOrderId == po.Id)
                        .Sum(p => p.PaymentAmount),
                    Status = GetPaymentStatus(po.TotalAmount, 
                        supplier.Payments
                            .Where(p => p.PurchaseOrderId == po.Id)
                            .Sum(p => p.PaymentAmount))
                })
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            ViewBag.OrderDetails = orderDetails;
            
            return View(supplier);
        }

        private string GetPaymentStatus(decimal totalAmount, decimal paidAmount)
        {
            if (paidAmount == 0) return "Chua thanh toán";
            if (paidAmount >= totalAmount) return "ã thanh toán";
            return "Thanh toán mt phn";
        }

        // POST: SupplierDetail/MakePayment
        [HttpPost]
        public async Task<IActionResult> MakePayment([FromBody] SupplierPaymentRequest request)
        {
            try
            {
                if (request.PaymentAmount <= 0)
                {
                    return Json(new { success = false, message = "S tin thanh toán phai l 0" });
                }

                var supplier = await _context.Suppliers.FindAsync(request.SupplierId);
                if (supplier == null)
                {
                    return Json(new { success = false, message = "Không tìm tìm nhà cung cp" });
                }

                var purchaseOrder = await _context.PurchaseOrders.FindAsync(request.PurchaseOrderId);
                if (purchaseOrder == null || purchaseOrder.Status != "Approved")
                {
                    return Json(new { success = false, message = "Phiu nhp không hp l" });
                }

                // Check if payment exceeds remaining amount
                var currentPaid = await _context.SupplierPayments
                    .Where(p => p.PurchaseOrderId == request.PurchaseOrderId)
                    .SumAsync(p => p.PaymentAmount);
                
                var remainingAmount = purchaseOrder.TotalAmount - currentPaid;
                if (request.PaymentAmount > remainingAmount)
                {
                    return Json(new { success = false, message = "S tin thanh toán v qut công nò" });
                }

                var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                int? userId = null;
                if (int.TryParse(userIdStr, out int uid))
                {
                    userId = uid;
                }

                using var transaction = await _context.Database.BeginTransactionAsync();

                // Create payment record
                var payment = new SupplierPayment
                {
                    SupplierId = request.SupplierId,
                    PurchaseOrderId = request.PurchaseOrderId,
                    PaymentAmount = request.PaymentAmount,
                    PaymentMethod = request.PaymentMethod,
                    Note = request.Note,
                    CreatedByUserId = userId,
                    PaymentDate = DateTime.Now
                };

                _context.SupplierPayments.Add(payment);

                // Update supplier debt summary
                var totalPaid = await _context.SupplierPayments
                    .Where(p => p.SupplierId == request.SupplierId)
                    .SumAsync(p => p.PaymentAmount);
                
                var totalDebt = await _context.PurchaseOrders
                    .Where(po => po.SupplierId == request.SupplierId && po.Status == "Approved")
                    .SumAsync(po => po.TotalAmount);

                supplier.TotalPaid = totalPaid;
                supplier.TotalDebt = totalDebt;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Json(new { 
                    success = true, 
                    message = "Thanh toán thành công",
                    newRemainingDebt = supplier.RemainingDebt
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lùi thanh toán: " + ex.Message });
            }
        }

        // GET: SupplierDetail/GetPaymentHistory/5
        public async Task<IActionResult> GetPaymentHistory(int supplierId)
        {
            var payments = await _context.SupplierPayments
                .Where(p => p.SupplierId == supplierId)
                .Include(p => p.PurchaseOrder)
                .Include(p => p.CreatedByUser)
                .OrderByDescending(p => p.PaymentDate)
                .Select(p => new
                {
                    p.Id,
                    p.PaymentAmount,
                    p.PaymentMethod,
                    p.Note,
                    p.PaymentDate,
                    PurchaseOrderCode = p.PurchaseOrder.Code,
                    CreatedByUserName = p.CreatedByUser.FullName
                })
                .ToListAsync();

            return Json(payments);
        }
    }

    public class SupplierPaymentRequest
    {
        public int SupplierId { get; set; }
        public int PurchaseOrderId { get; set; }
        public decimal PaymentAmount { get; set; }
        public string PaymentMethod { get; set; } = "Cash";
        public string? Note { get; set; }
    }
}
