using System.Text.Json;
using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Models;
using Hangfire;
using Microsoft.AspNetCore.DataProtection;

namespace Bds.BuildingBlocks.Infrastructure.BackgroundJobs;

public sealed class EmailJob(IEmailSender sender, IDataProtectionProvider protection)
{
    [AutomaticRetry(Attempts = 3)]
    public async Task SendAsync(string protectedPayload, CancellationToken cancellationToken)
    {
        var json = protection.CreateProtector("Bds.EmailJob.v1").Unprotect(protectedPayload);
        var message = JsonSerializer.Deserialize<EmailMessage>(json)
            ?? throw new InvalidOperationException("Invalid email payload.");
        try
        {
            await sender.SendAsync(message, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception)
        {
            // Do not persist SMTP errors containing recipients, message bodies or OTPs in job history.
            throw new InvalidOperationException("Không thể gửi email. Vui lòng kiểm tra cấu hình SMTP và kết nối.");
        }
    }
}
