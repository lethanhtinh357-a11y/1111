
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models.ViewModels;

namespace SupermarketManagement.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly SupermarketContext _context;

        public DashboardController(SupermarketContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["ActiveMenu"] = "Dashboard";

            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            var monthStart = new DateTime(today.Year, today.Month, 1);

            var vm = new DashboardViewModel
            {
                TotalProducts = await _context.Products.CountAsync(),
                TotalOrders = await _context.Orders.CountAsync(o => o.OrderDate >= today && o.OrderDate < tomorrow),
                TotalCustomers = await _context.Customers.CountAsync(),
                TodayRevenue = await _context.Orders
                    .Where(o => o.OrderDate >= today && o.OrderDate < tomorrow && o.Status == "Completed")
                    .SumAsync(o => (decimal?)o.TotalAmount) ?? 0,
                MonthRevenue = await _context.Orders
                    .Where(o => o.OrderDate >= monthStart && o.Status == "Completed")
                    .SumAsync(o => (decimal?)o.TotalAmount) ?? 0,
                LowStockCount = await _context.Products.CountAsync(p => p.StockQuantity < 10),
                RecentOrders = await _context.Orders
                    .Include(o => o.Customer)
                    .Include(o => o.User)
                    .OrderByDescending(o => o.OrderDate)
                    .Take(10)
                    .ToListAsync(),
                LowStockProducts = await _context.Products
                    .Where(p => p.StockQuantity < 10)
                    .OrderBy(p => p.StockQuantity)
                    .Take(20)
                    .ToListAsync()
            };

            // Doanh thu 6 tháng gần nhất
            var sixMonthsAgo = monthStart.AddMonths(-5);
            var revenues = await _context.Orders
                .Where(o => o.OrderDate >= sixMonthsAgo && o.Status == "Completed")
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Amount = g.Sum(x => x.TotalAmount)
                }).ToListAsync();

            vm.MonthlyRevenues = revenues
                .OrderBy(r => r.Year).ThenBy(r => r.Month)
                .Select(r => new MonthlyRevenue($"{r.Month:00}/{r.Year}", r.Amount))
                .ToList();

            // Top 5 sản phẩm bán chạy trong tháng
            var topProducts = await _context.OrderDetails
                .Where(od => od.Order!.OrderDate >= monthStart && od.Order.Status == "Completed")
                .GroupBy(od => od.ProductId)
                .Select(g => new { ProductId = g.Key, Qty = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Qty)
                .Take(5)
                .Join(_context.Products, x => x.ProductId, p => p.ProductId,
                    (x, p) => new TopProduct(p.ProductName, x.Qty))
                .ToListAsync();

            vm.TopSellingProducts = topProducts;

            return View(vm);
        }
    }
}
