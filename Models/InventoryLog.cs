namespace SupermarketManagement.Models
{
    public class InventoryLog
    {
        public int LogId { get; set; }
        public int ProductId { get; set; }
        public int ChangeQuantity { get; set; }
        public string? LogType { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Product? Product { get; set; }
    }
}

