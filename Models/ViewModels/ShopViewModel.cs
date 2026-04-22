using SupermarketManagement.Models;

namespace SupermarketManagement.Models.ViewModels
{
    public class ShopViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
        public string? SearchKeyword { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public string? Sort { get; set; }
    }

    // Helper to get active discount for a product
    public static class ProductDiscountHelper
    {
        public static decimal? GetSalePrice(Product p)
        {
            var now = DateTime.Now;
            var active = p.ProductDiscounts?
                .FirstOrDefault(pd => pd.Discount != null
                    && pd.Discount.StartDate <= now
                    && pd.Discount.EndDate >= now);
            if (active == null) return null;
            return Math.Round(p.Price * (1 - active.Discount!.DiscountPercent / 100), 0);
        }

        public static decimal? GetDiscountPercent(Product p)
        {
            var now = DateTime.Now;
            var active = p.ProductDiscounts?
                .FirstOrDefault(pd => pd.Discount != null
                    && pd.Discount.StartDate <= now
                    && pd.Discount.EndDate >= now);
            return active?.Discount?.DiscountPercent;
        }
    }

    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Subtotal => Price * Quantity;
    }

    public class CartViewModel
    {
        public List<CartItemViewModel> Items { get; set; } = new();
        public decimal Total => Items.Sum(i => i.Subtotal);
    }

    public class CheckoutViewModel
    {
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string PaymentMethod { get; set; } = "COD";
        public List<CartItemViewModel> Items { get; set; } = new();
        public decimal Total => Items.Sum(i => i.Subtotal);
    }

    public class CustomerRegisterViewModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
    }
}
