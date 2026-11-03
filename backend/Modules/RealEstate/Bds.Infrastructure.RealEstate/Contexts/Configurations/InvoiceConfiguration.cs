using Bds.Domain.RealEstate.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bds.Infrastructure.RealEstate.Contexts.Configurations;

public sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Code).HasMaxLength(500);
        builder.Property(x => x.Amount).HasPrecision(18, 0);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.Status).HasMaxLength(500);
        builder.Property(x => x.Version).HasDefaultValue(1);
        builder.Property(x => x.PaymentReference).HasMaxLength(500);
        builder.Property(x => x.CancellationReason).HasMaxLength(2000);
        builder.Property(x => x.PdfKey).HasMaxLength(500);
        builder.Property(x => x.PdfHash).HasMaxLength(64);
        builder.HasOne<Contract>().WithMany().HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.Code).IsUnique();
    }
}
