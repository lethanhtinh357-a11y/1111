namespace SupermarketManagement.Models
{
    public class SupplierPayment
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int PurchaseOrderId { get; set; }
        public decimal PaymentAmount { get; set; }
        public string PaymentMethod { get; set; } = "Cash"; // Cash, Transfer, Bank
        public string? Note { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public int? CreatedByUserId { get; set; }

        public Supplier Supplier { get; set; } = null!;
        public PurchaseOrder PurchaseOrder { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
    }
}
