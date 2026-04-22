using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;
using SupermarketManagement.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SupermarketManagement.Controllers
{
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class InventoryHistoryController : Controller
    {
        private readonly SupermarketContext _context;

        public InventoryHistoryController(SupermarketContext context)
        {
            _context = context;
        }

        // GET: InventoryHistory/Product/5
        public async Task<IActionResult> ProductHistory(int productId)
        {
            ViewData["ActiveMenu"] = "Product";
            
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == productId);

            if (product == null)
            {
                return NotFound();
            }

            // Get all inventory logs for this product
            var inventoryLogs = await _context.InventoryLogs
                .Where(il => il.ProductId == productId)
                .OrderByDescending(il => il.CreatedAt)
                .Take(50) // Limit to last 50 records
                .ToListAsync();

            // Get purchase order details (imports)
            var importHistory = await _context.PurchaseOrderDetails
                .Include(pod => pod.PurchaseOrder)
                    .ThenInclude(po => po.Supplier)
                .Include(pod => pod.PurchaseOrder)
                    .ThenInclude(po => po.CreatedByUser)
                .Where(pod => pod.ProductId == productId 
                    && pod.PurchaseOrder.Status == "Approved")
                .OrderByDescending(pod => pod.PurchaseOrder.CreatedAt)
                .Take(20)
                .Select(pod => new
                {
                    Type = "Import",
                    Date = pod.PurchaseOrder.CreatedAt,
                    Quantity = pod.Quantity,
                    UnitCost = pod.UnitCost,
                    TotalCost = pod.Quantity * pod.UnitCost,
                    Supplier = pod.PurchaseOrder.Supplier.SupplierName,
                    User = pod.PurchaseOrder.CreatedByUser.FullName,
                    Note = $"Nhp kho - Phiu #{pod.PurchaseOrder.Code}",
                    BatchNumber = pod.BatchNumber,
                    ExpiryDate = pod.ExpiryDate,
                    StockAfter = 0 // Will be calculated
                })
                .ToListAsync();

            // Get stock transfers (exports to branches)
            var transferHistory = await _context.StockTransferDetails
                .Include(std => std.StockTransfer)
                    .ThenInclude(st => st.ExportedByUser)
                .Where(std => std.ProductId == productId)
                .OrderByDescending(std => std.StockTransfer.CreatedAt)
                .Take(20)
                .Select(std => new
                {
                    Type = "Transfer",
                    Date = std.StockTransfer.CreatedAt,
                    Quantity = std.Quantity,
                    UnitCost = 0m,
                    TotalCost = 0m,
                    Supplier = (string)null,
                    User = std.StockTransfer.ExportedByUser.FullName,
                    Note = $"Xuát chi nhánh - {std.StockTransfer.DestinationBranch}",
                    BatchNumber = (string)null,
                    ExpiryDate = (DateTime?)null,
                    StockAfter = 0
                })
                .ToListAsync();

            // Get sales (POS)
            var salesHistory = await _context.OrderDetails
                .Include(od => od.Order)
                    .ThenInclude(o => o.User)
                .Where(od => od.ProductId == productId 
                    && od.Order.Status == "Completed")
                .OrderByDescending(od => od.Order.OrderDate)
                .Take(20)
                .Select(od => new
                {
                    Type = "Sale",
                    Date = od.Order.OrderDate,
                    Quantity = od.Quantity,
                    UnitCost = od.Price,
                    TotalCost = od.Total,
                    Supplier = (string)null,
                    User = od.Order.User.FullName,
                    Note = "Bán hàng POS",
                    BatchNumber = (string)null,
                    ExpiryDate = (DateTime?)null,
                    StockAfter = 0,
                    OrderType = "POS"
                })
                .ToListAsync();

            // Combine all histories
            var allHistory = new List<object>();
            allHistory.AddRange(importHistory);
            allHistory.AddRange(transferHistory);
            allHistory.AddRange(salesHistory);

            // Sort by date and calculate running stock
            var sortedHistory = allHistory
                .OrderByDescending(x => ((dynamic)x).Date)
                .ToList();

            // Calculate running stock
            int runningStock = product.StockQuantity;
            foreach (var item in sortedHistory)
            {
                var dynamicItem = (dynamic)item;
                dynamicItem.StockAfter = runningStock;
                
                if (dynamicItem.Type == "Import")
                {
                    runningStock -= dynamicItem.Quantity;
                }
                else
                {
                    runningStock += dynamicItem.Quantity;
                }
            }

            // Group by type for summary
            var summary = new
            {
                TotalImports = importHistory.Sum(x => x.Quantity),
                TotalTransfers = transferHistory.Sum(x => x.Quantity),
                TotalSales = salesHistory.Sum(x => x.Quantity),
                CurrentStock = product.StockQuantity,
                StockDisplay = UnitConversionHelper.GetStockDisplay(
                    product.StockQuantity, 
                    product.ConversionRatio, 
                    product.SmallUnit, 
                    product.LargeUnit)
            };

            ViewBag.InventoryLogs = inventoryLogs;
            ViewBag.History = sortedHistory.Take(30); // Show last 30 records
            ViewBag.Summary = summary;

            return View(product);
        }

        // GET: InventoryHistory/Index
        public async Task<IActionResult> Index()
        {
            ViewData["ActiveMenu"] = "Inventory";
            
            // Get recent inventory activities
            var recentActivities = await _context.InventoryLogs
                .Include(il => il.Product)
                .OrderByDescending(il => il.CreatedAt)
                .Take(100)
                .ToListAsync();

            // Get low stock products
            var lowStockProducts = await _context.Products
                .Where(p => p.StockQuantity <= 10)
                .OrderBy(p => p.StockQuantity)
                .Take(20)
                .ToListAsync();

            // Get expiring products (if they have expiry info)
            var expiringProducts = await _context.ProductBatches
                .Include(pb => pb.Product)
                .Where(pb => pb.ExpiryDate.HasValue 
                    && pb.ExpiryDate.Value <= DateTime.Now.AddDays(30))
                .OrderBy(pb => pb.ExpiryDate)
                .Take(20)
                .ToListAsync();

            ViewBag.RecentActivities = recentActivities;
            ViewBag.LowStockProducts = lowStockProducts;
            ViewBag.ExpiringProducts = expiringProducts;

            return View();
        }

        // GET: InventoryHistory/StockMovements
        public async Task<IActionResult> StockMovements(DateTime? fromDate, DateTime? toDate, int? productId)
        {
            ViewData["ActiveMenu"] = "Inventory";
            
            fromDate ??= DateTime.Today.AddDays(-30);
            toDate ??= DateTime.Today;

            var query = _context.InventoryLogs
                .Include(il => il.Product)
                .Where(il => il.CreatedAt.Date >= fromDate.Value.Date 
                    && il.CreatedAt.Date <= toDate.Value.Date);

            if (productId.HasValue)
            {
                query = query.Where(il => il.ProductId == productId);
            }

            var movements = await query
                .OrderByDescending(il => il.CreatedAt)
                .ToListAsync();

            ViewBag.Products = await _context.Products.OrderBy(p => p.ProductName).ToListAsync();
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            ViewBag.SelectedProductId = productId;

            return View(movements);
        }
    }
}
