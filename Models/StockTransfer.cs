namespace SupermarketManagement.Models
{
    public class StockTransfer
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string DestinationBranch { get; set; } = string.Empty;
        public string? DestinationAddress { get; set; }
        public string? ReceivedBy { get; set; }
        public string? Note { get; set; }
        // Draft, Exported, Cancelled
        public string Status { get; set; } = "Draft";
        public int? ExportedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ExportedAt { get; set; }

        public User? ExportedByUser { get; set; }
        public ICollection<StockTransferDetail> Details { get; set; } = new List<StockTransferDetail>();
    }

    public class StockTransferDetail
    {
        public int Id { get; set; }
        public int StockTransferId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string? Note { get; set; }

        public StockTransfer StockTransfer { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
