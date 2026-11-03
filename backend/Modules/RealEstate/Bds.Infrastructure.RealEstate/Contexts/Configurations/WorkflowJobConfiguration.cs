using Bds.Domain.RealEstate.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bds.Infrastructure.RealEstate.Contexts.Configurations;

public sealed class WorkflowJobConfiguration : IEntityTypeConfiguration<WorkflowJob>
{
    public void Configure(EntityTypeBuilder<WorkflowJob> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Kind).HasMaxLength(500);
        builder.Property(x => x.Payload).HasColumnType("text");
        builder.Property(x => x.Status).HasMaxLength(500);
        builder.HasIndex(x => new { x.Kind, x.ResourceId }).IsUnique();
        builder.HasIndex(x => new { x.Status, x.NextAttemptAt });
    }
}
