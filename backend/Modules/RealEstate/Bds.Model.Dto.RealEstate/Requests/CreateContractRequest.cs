namespace Bds.Model.Dto.RealEstate.Requests;

public sealed class CreateContractRequest
{
    public Guid ListingId { get; init; }
    public Guid CustomerId { get; init; }
    public decimal Price { get; init; }
    public int? Months { get; init; }
    public DateTime? StartDate { get; init; }
    public string Terms { get; init; } = "";
    public decimal CommissionRate { get; init; }
}
