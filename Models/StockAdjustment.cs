namespace SupermarketManagement.Models
{
    public class StockAdjustment
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        // Draft, Approved, Rejected
        public string Status { get; set; } = "Draft";
        public int? CreatedByUserId { get; set; }
        public int? ApprovedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ApprovedAt { get; set; }

        public User? CreatedByUser { get; set; }
        public User? ApprovedByUser { get; set; }
        public ICollection<StockAdjustmentDetail> Details { get; set; } = new List<StockAdjustmentDetail>();
    }

    public class StockAdjustmentDetail
    {
        public int Id { get; set; }
        public int StockAdjustmentId { get; set; }
        public int ProductId { get; set; }
        public int OldQty { get; set; }
        public int NewQty { get; set; }
        public decimal CostPrice { get; set; }

        public StockAdjustment StockAdjustment { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
