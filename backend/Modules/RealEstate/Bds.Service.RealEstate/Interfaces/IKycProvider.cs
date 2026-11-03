namespace Bds.Service.RealEstate.Interfaces;

public interface IKycProvider
{
    Task<(string Status, string Reason)> VerifyAsync(string identityNumber, CancellationToken ct);
}
