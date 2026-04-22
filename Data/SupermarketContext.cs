
using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Models;

namespace SupermarketManagement.Data
{
    public class SupermarketContext : DbContext
    {
        public SupermarketContext(DbContextOptions<SupermarketContext> options) : base(options) { }

        // Core
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<InventoryLog> InventoryLogs { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<ProductDiscount> ProductDiscounts { get; set; }

        // Warehouse Management
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }
        public DbSet<ProductBatch> ProductBatches { get; set; }
        public DbSet<SupplierPayment> SupplierPayments { get; set; }
        public DbSet<InventoryCount> InventoryCounts { get; set; }
        public DbSet<InventoryCountDetail> InventoryCountDetails { get; set; }
        public DbSet<StockAdjustment> StockAdjustments { get; set; }
        public DbSet<StockAdjustmentDetail> StockAdjustmentDetails { get; set; }
        public DbSet<StockTransfer> StockTransfers { get; set; }
        public DbSet<StockTransferDetail> StockTransferDetails { get; set; }

        // Audit
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InventoryLog>().HasKey(l => l.LogId);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price).HasColumnType("decimal(10,2)");
            modelBuilder.Entity<Product>()
                .Property(p => p.CostPrice).HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount).HasColumnType("decimal(12,2)");
            modelBuilder.Entity<Order>()
                .Property(o => o.DiscountAmount).HasColumnType("decimal(12,2)");
            modelBuilder.Entity<Order>()
                .Property(o => o.Paid).HasColumnType("decimal(12,2)");
            modelBuilder.Entity<Order>()
                .Property(o => o.SecondaryPaid).HasColumnType("decimal(12,2)");

            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.Price).HasColumnType("decimal(10,2)");
            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.Total).HasColumnType("decimal(12,2)");

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount).HasColumnType("decimal(12,2)");

            modelBuilder.Entity<Discount>()
                .Property(d => d.DiscountPercent).HasColumnType("decimal(5,2)");

            // PurchaseOrder
            modelBuilder.Entity<PurchaseOrder>()
                .Property(p => p.TotalAmount).HasColumnType("decimal(14,2)");
            modelBuilder.Entity<PurchaseOrder>()
                .HasOne(p => p.CreatedByUser)
                .WithMany()
                .HasForeignKey(p => p.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PurchaseOrder>()
                .HasOne(p => p.ApprovedByUser)
                .WithMany()
                .HasForeignKey(p => p.ApprovedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PurchaseOrderDetail>()
                .Property(d => d.UnitCost).HasColumnType("decimal(10,2)");
            modelBuilder.Entity<PurchaseOrderDetail>()
                .Property(d => d.TotalCost).HasColumnType("decimal(12,2)");

            // ProductBatch
            modelBuilder.Entity<ProductBatch>()
                .Property(b => b.UnitCost).HasColumnType("decimal(10,2)");

            // StockAdjustment
            modelBuilder.Entity<StockAdjustment>()
                .HasOne(s => s.CreatedByUser)
                .WithMany()
                .HasForeignKey(s => s.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<StockAdjustment>()
                .HasOne(s => s.ApprovedByUser)
                .WithMany()
                .HasForeignKey(s => s.ApprovedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockAdjustmentDetail>()
                .Property(d => d.CostPrice).HasColumnType("decimal(10,2)");

            // InventoryCountDetail
            modelBuilder.Entity<InventoryCountDetail>()
                .Property(d => d.CostPrice).HasColumnType("decimal(10,2)");

            // StockTransfer
            modelBuilder.Entity<StockTransfer>()
                .HasOne(s => s.ExportedByUser)
                .WithMany()
                .HasForeignKey(s => s.ExportedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
