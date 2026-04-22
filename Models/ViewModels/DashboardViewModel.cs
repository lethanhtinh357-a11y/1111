namespace SupermarketManagement.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public int TotalCustomers { get; set; }
        public decimal TodayRevenue { get; set; }
        public decimal MonthRevenue { get; set; }
        public int LowStockCount { get; set; }
        public List<Order> RecentOrders { get; set; } = new();
        public List<Product> LowStockProducts { get; set; } = new();
        public List<MonthlyRevenue> MonthlyRevenues { get; set; } = new();
        public List<TopProduct> TopSellingProducts { get; set; } = new();
    }

    public record MonthlyRevenue(string Month, decimal Amount);
    public record TopProduct(string Name, int Quantity);
}

