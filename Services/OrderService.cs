using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Helpers;
using SupermarketManagement.Models;
using X.PagedList;

namespace SupermarketManagement.Services
{
    public class OrderService : IOrderService
    {
        private readonly SupermarketContext _context;

        public OrderService(SupermarketContext context)
        {
            _context = context;
        }

        public async Task<IPagedList<Order>> GetPagedOrdersAsync(string? status, DateTime? from, DateTime? to, int page)
        {
            var query = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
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
                var toDate = to.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(o => o.OrderDate <= toDate);
            }

            query = query.OrderByDescending(o => o.OrderDate);

            return await query.ToPagedListAsync(page, 15);
        }

        public Task<Order?> GetDetailAsync(int id)
        {
            return _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Include(o => o.Payments)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == id);
            if (order == null) return;
            order.Status = status;
            await _context.SaveChangesAsync();
        }

        public async Task CancelAsync(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return;

            order.Status = "Cancelled";

            var productIds = order.OrderDetails.Select(od => od.ProductId).Distinct().ToList();
            var products = await _context.Products.Where(p => productIds.Contains(p.ProductId)).ToListAsync();

            foreach (var detail in order.OrderDetails)
            {
                var product = products.FirstOrDefault(p => p.ProductId == detail.ProductId);
                if (product != null)
                {
                    product.StockQuantity += detail.Quantity;
                    _context.InventoryLogs.Add(new InventoryLog
                    {
                        ProductId = product.ProductId,
                        ChangeQuantity = detail.Quantity,
                        LogType = "Adjust",
                        Note = "Order cancelled",
                        CreatedAt = DateTime.Now
                    });
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}

