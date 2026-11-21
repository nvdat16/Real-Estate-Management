namespace Bds.Model.Dto.RealEstate.Responses;

public sealed class PeriodCountResponse
{
    public DateOnly Period { get; init; }
    public string Status { get; init; } = null!;
    public long Count { get; init; }
}
