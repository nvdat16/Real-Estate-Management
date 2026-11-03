namespace Bds.Model.Dto.RealEstate.Requests;

public sealed class ReviewKycRequest
{
    public int Version { get; init; }
    public string Status { get; init; } = "";
    public string Reason { get; init; } = "";
}
