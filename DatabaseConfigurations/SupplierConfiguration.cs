using BillManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillManagementSystem.DatabaseConfigurations
{
    public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.ToTable("Supplier");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(s => s.SupplierName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(s => s.SupplierMobileNumber)
                   .IsRequired()
                   .HasMaxLength(15);

            builder.Property(s => s.CreatedAt)
               .HasColumnType("datetime")
               .HasDefaultValueSql("GETDATE()")
               .IsRequired();

            builder.Property(s => s.LastModifiedAt)
                   .HasColumnType("datetime");
        }
    }
}
