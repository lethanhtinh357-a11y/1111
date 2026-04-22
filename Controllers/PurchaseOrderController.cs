using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;
using SupermarketManagement.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SupermarketManagement.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class PurchaseOrderController : Controller
    {
        private readonly SupermarketContext _context;
        private readonly ProductCostService _costService;

        public PurchaseOrderController(SupermarketContext context, ProductCostService costService)
        {
            _context = context;
            _costService = costService;
        }

        // GET: PurchaseOrder
        public async Task<IActionResult> Index()
        {
            ViewData["ActiveMenu"] = "PurchaseOrder";
            
            var orders = await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.CreatedByUser)
                .Include(po => po.ApprovedByUser)
                .OrderByDescending(po => po.CreatedAt)
                .ToListAsync();
                
            return View(orders);
        }

        // GET: PurchaseOrder/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.CreatedByUser)
                .Include(po => po.ApprovedByUser)
                .Include(po => po.Details)
                    .ThenInclude(pod => pod.Product)
                .FirstOrDefaultAsync(po => po.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: PurchaseOrder/Approve/5
        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var order = await _context.PurchaseOrders
                    .Include(po => po.Details)
                    .FirstOrDefaultAsync(po => po.Id == id);

                if (order == null)
                {
                    return Json(new { success = false, message = "Không tìm tìm phiu nhp" });
                }

                if (order.Status != "Pending")
                {
                    return Json(new { success = false, message = "Phiu nhp không ch duyêt" });
                }

                var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                int? userId = null;
                if (int.TryParse(userIdStr, out int uid))
                {
                    userId = uid;
                }

                using var transaction = await _context.Database.BeginTransactionAsync();

                // Cp nhjnhng thái phiu
                order.Status = "Approved";
                order.ApprovedAt = DateTime.Now;
                order.ApprovedByUserId = userId;

                // Cng tn kho và cp nhjt giá nhp trung bình
                foreach (var detail in order.Details)
                {
                    var product = await _context.Products.FindAsync(detail.ProductId);
                    if (product != null)
                    {
                        // Cng tn kho
                        product.StockQuantity += detail.Quantity;
                        
                        // Ghi nhjt ký kho
                        _context.InventoryLogs.Add(new InventoryLog
                        {
                            ProductId = product.ProductId,
                            ChangeQuantity = detail.Quantity,
                            LogType = "Import",
                            Note = $"Nhp kho - Phiu #{order.Code}",
                            CreatedAt = DateTime.Now
                        });
                    }
                }

                await _context.SaveChangesAsync();

                // Cp nhjt giá nhp trung bình cho tt c sn phm trong phiu
                foreach (var detail in order.Details)
                {
                    await _costService.UpdateProductCostPriceAsync(detail.ProductId);
                }

                await transaction.CommitAsync();

                return Json(new { success = true, message = "Duyêt phiu nhp thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lùi duyêt phiu: " + ex.Message });
            }
        }

        // GET: PurchaseOrder/Create
        public IActionResult Create()
        {
            ViewData["ActiveMenu"] = "PurchaseOrder";
            ViewBag.Suppliers = _context.Suppliers.ToList();
            ViewBag.Products = _context.Products.ToList();
            return View();
        }

        // POST: PurchaseOrder/Create
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PurchaseOrderRequest request)
        {
            try
            {
                if (request.Details == null || !request.Details.Any())
                {
                    return Json(new { success = false, message = "Phiu nhp phai có sn phm" });
                }

                var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                int? userId = null;
                if (int.TryParse(userIdStr, out int uid))
                {
                    userId = uid;
                }

                using var transaction = await _context.Database.BeginTransactionAsync();

                // Tào mã phiu
                var orderCode = "PN" + DateTime.Now.ToString("yyMMddHHmmss");

                var order = new PurchaseOrder
                {
                    Code = orderCode,
                    SupplierId = request.SupplierId,
                    Note = request.Note,
                    Status = "Pending",
                    CreatedByUserId = userId,
                    CreatedAt = DateTime.Now,
                    TotalAmount = request.Details.Sum(d => d.Quantity * d.UnitCost),
                    Details = request.Details.Select(d => new PurchaseOrderDetail
                    {
                        ProductId = d.ProductId,
                        Quantity = d.Quantity,
                        UnitCost = d.UnitCost,
                        TotalCost = d.Quantity * d.UnitCost,
                        BatchNumber = d.BatchNumber,
                        ManufactureDate = d.ManufactureDate,
                        ExpiryDate = d.ExpiryDate
                    }).ToList()
                };

                _context.PurchaseOrders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Json(new { 
                    success = true, 
                    message = "Tào phiu nhp thành công",
                    orderId = order.Id,
                    orderCode = order.Code
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lùi tào phiu: " + ex.Message });
            }
        }

        // GET: PurchaseOrder/GetCostHistory/5
        public async Task<IActionResult> GetCostHistory(int productId)
        {
            var history = await _costService.GetCostPriceHistoryAsync(productId);
            return Json(history);
        }
    }

    public class PurchaseOrderRequest
    {
        public int SupplierId { get; set; }
        public string? Note { get; set; }
        public List<PurchaseOrderDetailRequest> Details { get; set; } = new();
    }

    public class PurchaseOrderDetailRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ManufactureDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
