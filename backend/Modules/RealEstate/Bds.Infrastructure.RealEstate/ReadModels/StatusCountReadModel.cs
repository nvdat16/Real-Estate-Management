namespace Bds.Infrastructure.RealEstate.ReadModels;

public sealed class StatusCountReadModel
{
    public string Status { get; init; } = null!;
    public string? Type { get; init; }
    public long Total { get; init; }
    public decimal Amount { get; init; }
}
