using System.ComponentModel.DataAnnotations;

namespace SupermarketManagement.Models
{
    public class Supplier
    {
        public int SupplierId { get; set; }

        [Required]
        public string SupplierName { get; set; } = string.Empty;

        public string? ContactName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Debt management fields
        public decimal TotalDebt { get; set; } = 0;
        public decimal TotalPaid { get; set; } = 0;
        public decimal RemainingDebt => TotalDebt - TotalPaid;

        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
        public ICollection<SupplierPayment> Payments { get; set; } = new List<SupplierPayment>();
    }
}

