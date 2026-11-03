using System.Security.Cryptography;
using System.Text;
using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Security;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;

namespace Bds.BuildingBlocks.Infrastructure.Security;

public sealed class SecretProtector(IDataProtectionProvider provider, IOptions<JwtOptions> options) : ISecretProtector
{
    public string Protect(string value) => provider.CreateProtector("Bds.Workflow.v1").Protect(value);
    public string Unprotect(string value) => provider.CreateProtector("Bds.Workflow.v1").Unprotect(value);
    public string Hash(string value)
    {
        var key = HMACSHA256.HashData(Encoding.UTF8.GetBytes(options.Value.SecretKey), "Bds.ContractOtp.v1"u8);
        return Convert.ToHexStringLower(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(value)));
    }
}
