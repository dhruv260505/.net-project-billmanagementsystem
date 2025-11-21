using BillManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillManagementSystem.DatabaseConfigurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customer");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.CustomerName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Address)
                   .HasMaxLength(255);

            builder.Property(c => c.MobileNumber)
                   .HasMaxLength(15);

            builder.Property(c => c.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}
