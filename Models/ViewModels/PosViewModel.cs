using System.Collections.Generic;
using SupermarketManagement.Models;

namespace SupermarketManagement.Models.ViewModels
{
    public class PosViewModel
    {
        public List<Category> Categories { get; set; } = new();
        public List<Customer> Customers { get; set; } = new();
    }

    public class PosOrderRequest
    {
        public int? CustomerId { get; set; }
        public string PaymentMethod { get; set; } = "Cash";
        public decimal Paid { get; set; }
        
        // Split payment
        public decimal PrimaryPaid { get; set; } = 0;
        public string PrimaryPaymentMethod { get; set; } = "Cash";
        public decimal SecondaryPaid { get; set; } = 0;
        public string SecondaryPaymentMethod { get; set; } = "";
        
        // Discount
        public string DiscountType { get; set; } = "none"; // none, percent, fixed
        public decimal DiscountValue { get; set; } = 0;
        public string DiscountNote { get; set; } = "";
        public List<PosItem> Items { get; set; } = new();
    }

    public class PosItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
