using Bds.Service.RealEstate.Interfaces;

namespace Bds.Service.RealEstate.Services;

public sealed class DemoKycProvider : IKycProvider
{
    public Task<(string Status, string Reason)> VerifyAsync(string identityNumber, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(identityNumber.EndsWith("999", StringComparison.Ordinal)
            ? ("Error", "Chế độ demo: mô phỏng lỗi nhà cung cấp.")
            : identityNumber.EndsWith("000", StringComparison.Ordinal)
                ? ("Rejected", "Chế độ demo: hồ sơ không đạt.")
                : ("Approved", "Chế độ demo: hồ sơ đạt; không phải xác thực danh tính thật."));
    }
}
