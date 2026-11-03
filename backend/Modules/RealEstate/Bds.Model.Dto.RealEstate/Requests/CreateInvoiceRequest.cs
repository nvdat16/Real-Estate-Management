namespace Bds.Model.Dto.RealEstate.Requests;

public sealed class CreateInvoiceRequest
{
    public Guid ContractId { get; init; }
    public string Code { get; init; } = "";
    public decimal Amount { get; init; }
    public string Description { get; init; } = "";
}
