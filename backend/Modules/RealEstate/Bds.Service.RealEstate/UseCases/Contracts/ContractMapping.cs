using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Model.Dto.RealEstate.Responses;

namespace Bds.Service.RealEstate.UseCases.Contracts;

public static class ContractMapping
{
    public static ContractResponse ToResponse(ContractReadModel row) => new()
    {
        Id = row.Id,
        ListingId = row.ListingId,
        CustomerId = row.CustomerId,
        AgentId = row.AgentId,
        PropertyId = row.PropertyId,
        Type = row.Type,
        Price = row.Price,
        Months = row.Months,
        StartDate = row.StartDate,
        Terms = row.Terms,
        CommissionRate = row.CommissionRate,
        CommissionAmount = row.CommissionAmount,
        TransactionValue = row.TransactionValue,
        Status = row.Status,
        Version = row.Version,
        ContentSnapshot = row.ContentSnapshot,
        ContentHash = row.ContentHash,
        CustomerSignedAt = row.CustomerSignedAt,
        AdminSignedAt = row.AdminSignedAt,
        PdfHash = row.PdfHash,
        RentalReleasedAt = row.RentalReleasedAt,
        CancellationReason = row.CancellationReason,
        CreatedAt = row.CreatedAt,
        UpdatedAt = row.UpdatedAt,
        CustomerUserId = row.CustomerUserId,
        CustomerName = row.CustomerName,
        CustomerEmail = row.CustomerEmail,
        AgentUserId = row.AgentUserId,
        AgentName = row.AgentName,
        AgentEmail = row.AgentEmail,
    };
}
