using BillManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class BillProfitSummaryConfiguration : IEntityTypeConfiguration<BillProfitSummary>
{
    public void Configure(EntityTypeBuilder<BillProfitSummary> builder)
    {
        builder.ToTable("BillProfitSummary");

        builder.HasKey(bps => bps.Id);

        builder.Property(bps => bps.TotalBuyingPrice)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

        builder.Property(bps => bps.TotalSellingPrice)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

        builder.Property(bps => bps.CreatedAt)
               .HasDefaultValueSql("GETDATE()");

        builder.Ignore(bps => bps.Profit); // Not mapped in DB

        builder.HasOne(bps => bps.Bill)
               .WithMany()
               .HasForeignKey(bps => bps.BillId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(bps => bps.Customer)
               .WithMany()
               .HasForeignKey(bps => bps.CustomerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
