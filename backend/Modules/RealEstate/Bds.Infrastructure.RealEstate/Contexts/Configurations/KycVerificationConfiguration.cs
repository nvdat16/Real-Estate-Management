using Bds.Domain.RealEstate.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bds.Infrastructure.RealEstate.Contexts.Configurations;

public sealed class KycVerificationConfiguration : IEntityTypeConfiguration<KycVerification>
{
    public void Configure(EntityTypeBuilder<KycVerification> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Status).HasMaxLength(500);
        builder.Property(x => x.EncryptedIdentity).HasColumnType("text");
        builder.Property(x => x.DocumentKey).HasMaxLength(500);
        builder.Property(x => x.DocumentType).HasMaxLength(500);
        builder.Property(x => x.DocumentHash).HasMaxLength(64);
        builder.Property(x => x.Provider).HasMaxLength(500);
        builder.Property(x => x.Reason).HasMaxLength(2000);
        builder.Property(x => x.Version).HasDefaultValue(1);
        builder.HasOne<Customer>().WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.CustomerId);
        builder.HasIndex(x => x.CustomerId).IsUnique().HasFilter("status = 'Pending'").HasDatabaseName("ix_kyc_pending_customer");
    }
}
