using Bds.Infrastructure.RealEstate.ReadModels;
using Bds.Model.Dto.RealEstate.Responses;

namespace Bds.Service.RealEstate.UseCases.Kyc;

public static class KycMapping
{
    public static KycResponse ToResponse(KycReadModel row) => new()
    {
        Id = row.Id,
        CustomerId = row.CustomerId,
        Status = row.Status,
        Provider = row.Provider,
        Reason = row.Reason,
        ReviewedBy = row.ReviewedBy,
        ReviewedAt = row.ReviewedAt,
        Version = row.Version,
        CreatedAt = row.CreatedAt,
        UpdatedAt = row.UpdatedAt,
        CustomerUserId = row.CustomerUserId,
        CustomerName = row.CustomerName,
        IsDemo = row.IsDemo,
    };
}
