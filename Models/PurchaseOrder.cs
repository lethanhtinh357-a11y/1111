namespace SupermarketManagement.Models
{
    public class PurchaseOrder
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public int? SupplierId { get; set; }
        public string? Note { get; set; }
        // Draft, Pending, Approved, Rejected
        public string Status { get; set; } = "Draft";
        public int? CreatedByUserId { get; set; }
        public int? ApprovedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ApprovedAt { get; set; }
        public decimal TotalAmount { get; set; }

        public Supplier? Supplier { get; set; }
        public User? CreatedByUser { get; set; }
        public User? ApprovedByUser { get; set; }
        public ICollection<PurchaseOrderDetail> Details { get; set; } = new List<PurchaseOrderDetail>();
    }
}
