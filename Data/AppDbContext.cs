using BillManagementSystem.DatabaseConfigurations;
using BillManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BillManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<ProductStock> ProductStocks { get; set; }
        public DbSet<BillCustomerMapping> BillCustomerMappings { get; set; }
        public DbSet<BillItem> BillItems { get; set; }

        public DbSet<Supplier> Suppliers { get; set; }

        public DbSet<SupplierInvoice> SupplierInvoices { get; set; }



        public DbSet<BillProfitSummary> BillProfitSummaries { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CustomerConfiguration());
            modelBuilder.ApplyConfiguration(new ProductConfiguration());
            modelBuilder.ApplyConfiguration(new ProductStockConfiguration());
            modelBuilder.ApplyConfiguration(new BillCustomerMappingConfiguration());
            modelBuilder.ApplyConfiguration(new BillItemConfiguration());
            modelBuilder.ApplyConfiguration(new BillProfitSummaryConfiguration());
            modelBuilder.ApplyConfiguration(new SupplierConfiguration());
            modelBuilder.ApplyConfiguration(new SupplierInvoiceConfiguration());
            modelBuilder.Entity<ProductStock>()
            .HasIndex(p => p.ProductId)
            .IsUnique();
            
        }
    }
}
