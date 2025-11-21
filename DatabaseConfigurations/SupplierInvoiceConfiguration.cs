using BillManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillManagementSystem.DatabaseConfigurations
{
    public class SupplierInvoiceConfiguration : IEntityTypeConfiguration<SupplierInvoice>
    {
        public void Configure(EntityTypeBuilder<SupplierInvoice> builder)
        {
            builder.ToTable("SupplierInvoice");

            builder.HasKey(si => si.InvoiceId);

            builder.Property(si => si.InvoiceId)
                   .ValueGeneratedOnAdd();

            builder.Property(si => si.Quantity)
                   .IsRequired();

            builder.Property(si => si.InvoiceDate)
                   .IsRequired();

            builder.Property(si => si.PaidAmount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(si => si.RemainingAmount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(si => si.TotalAmount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(si => si.LastModifiedAt)
                   .HasColumnType("datetime");

            builder.HasOne(si => si.Supplier)
                   .WithMany()
                   .HasForeignKey(si => si.SupplierId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(si => si.Product)
                   .WithMany()
                   .HasForeignKey(si => si.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
