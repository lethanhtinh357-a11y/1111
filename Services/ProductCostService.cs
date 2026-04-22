using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SupermarketManagement.Services
{
    public class ProductCostService
    {
        private readonly SupermarketContext _context;

        public ProductCostService(SupermarketContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Tính giá nhp trung bình theo s l cho sn phm
        /// Formula: (SL1 * Giá1 + SL2 * Giá2 + ...) / Tng SL
        /// </summary>
        public async Task<decimal> CalculateAverageCostPriceAsync(int productId)
        {
            var purchaseDetails = await _context.PurchaseOrderDetails
                .Include(pod => pod.PurchaseOrder)
                .Where(pod => pod.ProductId == productId 
                    && pod.PurchaseOrder.Status == "Approved")
                .ToListAsync();

            if (!purchaseDetails.Any())
            {
                return 0;
            }

            decimal totalCost = 0;
            int totalQuantity = 0;

            foreach (var detail in purchaseDetails)
            {
                totalCost += detail.Quantity * detail.UnitCost;
                totalQuantity += detail.Quantity;
            }

            return totalQuantity > 0 ? totalCost / totalQuantity : 0;
        }

        /// <summary>
        /// Cp nhjt giá nhp trung bình cho tt c sn phm
        /// </summary>
        public async Task UpdateAllProductCostPricesAsync()
        {
            var products = await _context.Products.ToListAsync();
            
            foreach (var product in products)
            {
                var avgCost = await CalculateAverageCostPriceAsync(product.ProductId);
                product.CostPrice = avgCost;
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Cp nhjt giá nhp cho mt sn phm sau khi có phiu nhp mi
        /// </summary>
        public async Task UpdateProductCostPriceAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product != null)
            {
                product.CostPrice = await CalculateAverageCostPriceAsync(productId);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Láy lch s giá nhp ca sn phm
        /// </summary>
        public async Task<object> GetCostPriceHistoryAsync(int productId)
        {
            var history = await _context.PurchaseOrderDetails
                .Include(pod => pod.PurchaseOrder)
                    .ThenInclude(po => po.Supplier)
                .Where(pod => pod.ProductId == productId 
                    && pod.PurchaseOrder.Status == "Approved")
                .OrderByDescending(pod => pod.PurchaseOrder.CreatedAt)
                .Select(pod => new
                {
                    Date = pod.PurchaseOrder.CreatedAt,
                    Supplier = pod.PurchaseOrder.Supplier.SupplierName,
                    Quantity = pod.Quantity,
                    UnitCost = pod.UnitCost,
                    TotalCost = pod.Quantity * pod.UnitCost,
                    BatchNumber = pod.BatchNumber,
                    ExpiryDate = pod.ExpiryDate
                })
                .ToListAsync();

            var currentAvgCost = await CalculateAverageCostPriceAsync(productId);

            return new
            {
                CurrentAverageCost = currentAvgCost,
                History = history
            };
        }
    }
}
