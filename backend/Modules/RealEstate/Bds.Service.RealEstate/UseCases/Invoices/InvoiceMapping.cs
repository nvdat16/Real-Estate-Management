using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Model.Dto.RealEstate.Responses;

namespace Bds.Service.RealEstate.UseCases.Invoices;

public static class InvoiceMapping
{
    public static InvoiceResponse ToResponse(InvoiceReadModel row) => new()
    {
        Id = row.Id,
        ContractId = row.ContractId,
        Code = row.Code,
        Amount = row.Amount,
        Description = row.Description,
        Status = row.Status,
        Version = row.Version,
        IssuedAt = row.IssuedAt,
        PaidAt = row.PaidAt,
        PaymentReference = row.PaymentReference,
        CancellationReason = row.CancellationReason,
        PdfHash = row.PdfHash,
        CreatedAt = row.CreatedAt,
        UpdatedAt = row.UpdatedAt,
        AgentUserId = row.AgentUserId,
        CustomerUserId = row.CustomerUserId,
    };
}
