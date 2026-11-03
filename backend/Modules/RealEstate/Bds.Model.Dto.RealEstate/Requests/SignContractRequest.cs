namespace Bds.Model.Dto.RealEstate.Requests;

public sealed class SignContractRequest
{
    public int Version { get; init; }
    public string Otp { get; init; } = "";
}
