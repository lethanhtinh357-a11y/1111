using System.ComponentModel.DataAnnotations;

namespace SupermarketManagement.Models.ViewModels
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }

        [Required]
        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; } = string.Empty;

        [Display(Name = "Mã vạch")]
        public string? Barcode { get; set; }

        [Display(Name = "Danh mục")]
        public int? CategoryId { get; set; }

        [Display(Name = "Nhà cung cấp")]
        public int? SupplierId { get; set; }

        [Display(Name = "Giá bán")]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Display(Name = "Giá nhập")]
        [Range(0, double.MaxValue)]
        public decimal CostPrice { get; set; }

        [Display(Name = "Tồn kho ban đầu")]
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        public string? ExistingImageUrl { get; set; }
    }
}

