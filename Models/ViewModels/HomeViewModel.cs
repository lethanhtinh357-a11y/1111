using SupermarketManagement.Models;

namespace SupermarketManagement.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Category> Categories { get; set; } = new();
        public List<Product> NewestProducts { get; set; } = new();
        public List<Product> SaleProducts { get; set; } = new();
        public List<Product> BestSellers { get; set; } = new();
    }
}
