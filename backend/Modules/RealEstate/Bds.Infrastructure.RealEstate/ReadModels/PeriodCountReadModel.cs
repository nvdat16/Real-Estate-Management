namespace Bds.Infrastructure.RealEstate.ReadModels;

public sealed class PeriodCountReadModel
{
    public DateTime Period { get; init; }
    public string Status { get; init; } = null!;
    public long Total { get; init; }
}
