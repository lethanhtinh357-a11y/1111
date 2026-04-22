namespace SupermarketManagement.Models
{
    public class InventoryCount
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        // Draft, Completed
        public string Status { get; set; } = "Draft";
        public int? CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }
        public string? Note { get; set; }

        public User? CreatedByUser { get; set; }
        public ICollection<InventoryCountDetail> Details { get; set; } = new List<InventoryCountDetail>();
    }

    public class InventoryCountDetail
    {
        public int Id { get; set; }
        public int InventoryCountId { get; set; }
        public int ProductId { get; set; }
        public int SystemQty { get; set; }
        public int ActualQty { get; set; }
        public decimal CostPrice { get; set; }

        public InventoryCount InventoryCount { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
