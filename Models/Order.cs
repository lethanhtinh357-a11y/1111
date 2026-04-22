
namespace SupermarketManagement.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public int? CustomerId { get; set; }
        public int? UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        public string? DiscountType { get; set; }
        public decimal DiscountValue { get; set; } = 0;
        public string? DiscountNote { get; set; }
        public string? PaymentMethod { get; set; }
        public decimal? Paid { get; set; }
        public decimal? SecondaryPaid { get; set; }
        public string? SecondaryPaymentMethod { get; set; }
        public string? Status { get; set; }

        // Cancellation fields
        public string? CancellationReason { get; set; }
        public DateTime? CancelledAt { get; set; }
        public string? CancelledBy { get; set; }

        // Refund fields
        public decimal? RefundAmount { get; set; }
        public string? RefundReason { get; set; }
        public DateTime? RefundedAt { get; set; }
        public string? RefundedBy { get; set; }

        public Customer? Customer { get; set; }
        public User? User { get; set; }
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
