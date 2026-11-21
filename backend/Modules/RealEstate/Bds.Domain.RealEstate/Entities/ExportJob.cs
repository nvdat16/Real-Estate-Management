using Bds.BuildingBlocks.Domain.Entities;

namespace Bds.Domain.RealEstate.Entities;

public sealed class ExportJob : BaseEntity
{
    public Guid RequestedBy { get; private set; }

    public bool IsAdmin { get; private set; }

    public string Type { get; private set; } = null!;

    public string Format { get; private set; } = null!;

    public string Filters { get; private set; } = null!;

    public string? FileKey { get; private set; }

    public string? FileHash { get; private set; }

    public string? FileName { get; private set; }

    public int? RowCount { get; private set; }

    public bool Truncated { get; private set; }

    public DateTime? CompletedAt { get; private set; }
}
