namespace Bds.Infrastructure.RealEstate.ReadModels;

public sealed class ImportErrorReadModel
{
    public int Row { get; init; }
    public string Field { get; init; } = null!;
    public string Code { get; init; } = null!;
}
