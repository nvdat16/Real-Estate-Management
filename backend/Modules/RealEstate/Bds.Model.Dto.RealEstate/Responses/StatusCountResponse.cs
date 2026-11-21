namespace Bds.Model.Dto.RealEstate.Responses;

public sealed class StatusCountResponse
{
    public string Status { get; init; } = null!;
    public long Count { get; init; }
    public decimal Amount { get; init; }
}
