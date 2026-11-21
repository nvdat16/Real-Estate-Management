namespace Bds.Infrastructure.RealEstate.ReadModels;

public class ExportJobReadModel
{
    public Guid Id { get; init; }
    public Guid RequestedBy { get; init; }
    public bool IsAdmin { get; init; }
    public string Type { get; init; } = null!;
    public string Format { get; init; } = null!;
    public string Filters { get; init; } = null!;
    public string Status { get; init; } = null!;
    public string? FileKey { get; init; }
    public string? FileHash { get; init; }
    public string? FileName { get; init; }
    public int? RowCount { get; init; }
    public bool Truncated { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? CompletedAt { get; init; }
}
