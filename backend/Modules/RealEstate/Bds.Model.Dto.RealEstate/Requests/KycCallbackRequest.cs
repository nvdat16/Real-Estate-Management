namespace Bds.Model.Dto.RealEstate.Requests;

public sealed class KycCallbackRequest
{
    public Guid Id { get; init; }
    public long Timestamp { get; init; }
    public string Status { get; init; } = "";
    public string Reason { get; init; } = "";
}
