using Bds.Domain.RealEstate.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bds.Infrastructure.RealEstate.Contexts.Configurations;

public sealed class CommissionConfiguration : IEntityTypeConfiguration<Commission>
{
    public void Configure(EntityTypeBuilder<Commission> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Amount).HasPrecision(18, 0);
        builder.Property(x => x.Rate).HasPrecision(18, 2);
        builder.Property(x => x.TransactionValue).HasPrecision(18, 0);
        builder.Property(x => x.Status).HasMaxLength(500);
        builder.Property(x => x.Version).HasDefaultValue(1);
        builder.Property(x => x.PaymentReference).HasMaxLength(500);
        builder.Property(x => x.CancellationReason).HasMaxLength(2000);
        builder.HasOne<Contract>().WithMany().HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Agent>().WithMany().HasForeignKey(x => x.AgentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.ContractId).IsUnique();
    }
}
