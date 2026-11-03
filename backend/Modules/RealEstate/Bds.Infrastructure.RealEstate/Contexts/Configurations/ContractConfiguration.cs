using Bds.Domain.RealEstate.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bds.Infrastructure.RealEstate.Contexts.Configurations;

public sealed class ContractConfiguration : IEntityTypeConfiguration<Contract>
{
    public void Configure(EntityTypeBuilder<Contract> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Type).HasMaxLength(500);
        builder.Property(x => x.Price).HasPrecision(18, 0);
        builder.Property(x => x.Terms).HasColumnType("text");
        builder.Property(x => x.CommissionRate).HasPrecision(18, 2);
        builder.Property(x => x.CommissionAmount).HasPrecision(18, 0);
        builder.Property(x => x.TransactionValue).HasPrecision(18, 0);
        builder.Property(x => x.Status).HasMaxLength(500);
        builder.Property(x => x.Version).HasDefaultValue(1);
        builder.Property(x => x.ContentSnapshot).HasColumnType("text");
        builder.Property(x => x.ContentHash).HasMaxLength(64);
        builder.Property(x => x.PdfKey).HasMaxLength(500);
        builder.Property(x => x.PdfHash).HasMaxLength(64);
        builder.Property(x => x.CancellationReason).HasMaxLength(2000);
        builder.HasOne<Listing>().WithMany().HasForeignKey(x => x.ListingId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Customer>().WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Agent>().WithMany().HasForeignKey(x => x.AgentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Property>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.PropertyId).IsUnique().HasFilter("status IN ('PendingSigning', 'Signed') AND rental_released_at IS NULL").HasDatabaseName("ix_contract_active_property");
    }
}
