using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SupermarketManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportController : Controller
    {
        private readonly SupermarketContext _context;

        public ReportController(SupermarketContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Revenue(DateTime? from, DateTime? to, string groupBy = "day")
        {
            ViewData["ActiveMenu"] = "Report_Revenue";
            
            DateTime startDate = from ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime endDate = to ?? DateTime.Now.Date;

            // Normalize time
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1).AddTicks(-1);

            var query = _context.Orders
                .Where(o => o.Status == "Completed" && o.OrderDate >= startDate && o.OrderDate <= endDate);

            var orders = await query.ToListAsync();

            var vm = new RevenueReportViewModel
            {
                FromDate = startDate,
                ToDate = endDate,
                GroupBy = groupBy,
                TotalOrders = orders.Count,
                TotalRevenue = orders.Sum(o => o.TotalAmount)
            };
            vm.AvgOrderValue = vm.TotalOrders > 0 ? vm.TotalRevenue / vm.TotalOrders : 0;

            if (groupBy == "month")
            {
                vm.ChartData = orders
                    .GroupBy(o => o.OrderDate.ToString("MM/yyyy"))
                    .Select(g => new RevenueData
                    {
                        Label = g.Key,
                        Revenue = g.Sum(o => o.TotalAmount),
                        Orders = g.Count()
                    })
                    .ToList();
            }
            else // Default to day
            {
                vm.ChartData = orders
                    .GroupBy(o => o.OrderDate.ToString("dd/MM/yyyy"))
                    .Select(g => new RevenueData
                    {
                        Label = g.Key,
                        Revenue = g.Sum(o => o.TotalAmount),
                        Orders = g.Count()
                    })
                    .OrderBy(d => DateTime.ParseExact(d.Label, "dd/MM/yyyy", null))
                    .ToList();
            }

            return View(vm);
        }

        public async Task<IActionResult> Inventory()
        {
            ViewData["ActiveMenu"] = "Report_Inventory";

            // Low stock (< 10)
            var lowStock = await _context.Products
                .Where(p => p.StockQuantity < 10)
                .OrderBy(p => p.StockQuantity)
                .ToListAsync();

            // Highest stock value (Top 20)
            var topValue = await _context.Products
                .Select(p => new ProductStockValue
                {
                    ProductName = p.ProductName,
                    StockQuantity = p.StockQuantity,
                    CostPrice = p.CostPrice,
                    TotalValue = p.StockQuantity * p.CostPrice
                })
                .OrderByDescending(p => p.TotalValue)
                .Take(20)
                .ToListAsync();

            // Import/Export this month
            var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var logs = await _context.InventoryLogs
                .Where(l => l.CreatedAt >= startOfMonth)
                .ToListAsync();

            var totalImport = logs.Where(l => l.LogType == "Import").Sum(l => l.ChangeQuantity);
            var totalExport = logs.Where(l => l.LogType == "Export").Sum(l => l.ChangeQuantity);

            var vm = new InventoryReportViewModel
            {
                LowStockProducts = lowStock,
                HighValueStocks = topValue,
                TotalImportThisMonth = totalImport,
                TotalExportThisMonth = totalExport
            };

            return View(vm);
        }
    }
}
