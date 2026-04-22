using System;
using System.Collections.Generic;
using SupermarketManagement.Models;

namespace SupermarketManagement.Models.ViewModels
{
    public class RevenueReportViewModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string GroupBy { get; set; } = "day";

        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AvgOrderValue { get; set; }

        public List<RevenueData> ChartData { get; set; } = new();
    }

    public class RevenueData
    {
        public string Label { get; set; } = "";
        public decimal Revenue { get; set; }
        public int Orders { get; set; }
    }

    public class InventoryReportViewModel
    {
        public List<Product> LowStockProducts { get; set; } = new();
        public List<ProductStockValue> HighValueStocks { get; set; } = new();
        public int TotalImportThisMonth { get; set; }
        public int TotalExportThisMonth { get; set; }
    }

    public class ProductStockValue 
    {
        public string ProductName { get; set; } = "";
        public int StockQuantity { get; set; }
        public decimal CostPrice { get; set; }
        public decimal TotalValue { get; set; }
    }
}
