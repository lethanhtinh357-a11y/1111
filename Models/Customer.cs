
namespace SupermarketManagement.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Online portal fields
        public string? Username { get; set; }
        public string? PasswordHash { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
