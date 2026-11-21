namespace Bds.Model.Dto.RealEstate.Responses;

public sealed class ExportJobResponse
{
    public Guid Id { get; init; }
    public string Type { get; init; } = null!;
    public string Format { get; init; } = null!;
    public string Status { get; init; } = null!;
    public DateOnly From { get; init; }
    public DateOnly To { get; init; }
    public string? FilterStatus { get; init; }
    public int? RowCount { get; init; }
    public bool Truncated { get; init; }
    public string? FileName { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? CompletedAt { get; init; }
}
