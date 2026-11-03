namespace Bds.Model.Dto.RealEstate.Requests;

public sealed class UpdateInvoiceRequest
{
    public int Version { get; init; }
    public decimal Amount { get; init; }
    public string Description { get; init; } = "";
}
