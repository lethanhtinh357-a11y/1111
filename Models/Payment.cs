namespace SupermarketManagement.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public decimal Amount { get; set; }
        public string? PaymentMethod { get; set; }

        public Order? Order { get; set; }
    }
}

