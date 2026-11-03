namespace Bds.Model.Dto.RealEstate.Responses;

public sealed class KycResponse
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public string Status { get; init; } = null!;
    public string Provider { get; init; } = null!;
    public string? Reason { get; init; }
    public Guid? ReviewedBy { get; init; }
    public DateTime? ReviewedAt { get; init; }
    public int Version { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public Guid CustomerUserId { get; init; }
    public string CustomerName { get; init; } = null!;
    public bool IsDemo { get; init; }
}
