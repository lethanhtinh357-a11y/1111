
using System.ComponentModel.DataAnnotations;

namespace SupermarketManagement.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        public string ProductName { get; set; } = string.Empty;

        public string? Barcode { get; set; }

        public int? CategoryId { get; set; }
        public int? SupplierId { get; set; }

        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }

        public int StockQuantity { get; set; } = 0;

        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Unit conversion fields
        public string SmallUnit { get; set; } = "cái"; // lon, chai, cái
        public string LargeUnit { get; set; } = "thùng"; // thùng, ki, bao
        public int ConversionRatio { get; set; } = 1; // 1 thùng = X lon
        public bool IsVisibleOnline { get; set; } = true; // Show/hide on website

        public Category? Category { get; set; }
        public Supplier? Supplier { get; set; }
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        public ICollection<ProductDiscount> ProductDiscounts { get; set; } = new List<ProductDiscount>();
        public ICollection<InventoryLog> InventoryLogs { get; set; } = new List<InventoryLog>();
    }
}
