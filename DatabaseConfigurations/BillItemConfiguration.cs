using BillManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillManagementSystem.DatabaseConfigurations
{
    public class BillItemConfiguration : IEntityTypeConfiguration<BillItem>
    {
        public void Configure(EntityTypeBuilder<BillItem> builder)
        {
            builder.ToTable("BillItem");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.BuyingPrice)
                   .HasColumnType("decimal(18,2)");

            builder.Property(b => b.SellingPrice)
                   .HasColumnType("decimal(18,2)");

            builder.Property(b => b.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.HasOne(b => b.Product)
                   .WithMany()
                   .HasForeignKey(b => b.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.ProductStock)
                   .WithMany()
                   .HasForeignKey(b => b.StockBatchId)
                   .OnDelete(DeleteBehavior.NoAction); // optional/nullable
        }
    }
}
