using BillManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillManagementSystem.DatabaseConfigurations
{
    public class BillCustomerMappingConfiguration : IEntityTypeConfiguration<BillCustomerMapping>
    {
        public void Configure(EntityTypeBuilder<BillCustomerMapping> builder)
        {
            builder.ToTable("BillCustomerMapping");

            builder.HasKey(b => b.BillId);

            builder.Property(b => b.PaidAmount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(b => b.RemainingAmount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(b => b.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.HasOne(b => b.Customer)
                   .WithMany()
                   .HasForeignKey(b => b.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(b => b.BillItems)
                   .WithOne(i => i.Bill)
                   .HasForeignKey(i => i.BillId);
        }
    }
}
