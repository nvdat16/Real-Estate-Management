using Bds.Domain.RealEstate.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bds.Infrastructure.RealEstate.Contexts.Configurations;

public sealed class ExportJobConfiguration : IEntityTypeConfiguration<ExportJob>
{
    public void Configure(EntityTypeBuilder<ExportJob> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Type).HasMaxLength(30);
        builder.Property(x => x.Format).HasMaxLength(10);
        builder.Property(x => x.Filters).HasColumnType("text");
        builder.Property(x => x.FileKey).HasMaxLength(500);
        builder.Property(x => x.FileHash).HasMaxLength(64);
        builder.Property(x => x.FileName).HasMaxLength(200);
        builder.HasIndex(x => new { x.RequestedBy, x.CreatedAt });
    }
}
