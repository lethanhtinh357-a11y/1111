namespace SupermarketManagement.Models
{
    public class ProductBatch
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int? PurchaseOrderDetailId { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int RemainingQty { get; set; }
        public decimal UnitCost { get; set; }
        public DateTime? ManufactureDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime ReceivedAt { get; set; } = DateTime.Now;

        public Product Product { get; set; } = null!;
    }
}
