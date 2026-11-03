using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Model.Dto.RealEstate.Responses;

namespace Bds.Service.RealEstate.UseCases.Commissions;

public static class CommissionMapping
{
    public static CommissionResponse ToResponse(CommissionReadModel row) => new()
    {
        Id = row.Id,
        ContractId = row.ContractId,
        AgentId = row.AgentId,
        Amount = row.Amount,
        Rate = row.Rate,
        TransactionValue = row.TransactionValue,
        Status = row.Status,
        Version = row.Version,
        ApprovedAt = row.ApprovedAt,
        ApprovedBy = row.ApprovedBy,
        PaidAt = row.PaidAt,
        PaidBy = row.PaidBy,
        PaymentReference = row.PaymentReference,
        CancellationReason = row.CancellationReason,
        CreatedAt = row.CreatedAt,
        UpdatedAt = row.UpdatedAt,
        AgentUserId = row.AgentUserId,
        CustomerUserId = row.CustomerUserId,
    };
}
