using System.Text.Json;
using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Models;
using Hangfire;
using Microsoft.AspNetCore.DataProtection;

namespace Bds.BuildingBlocks.Infrastructure.BackgroundJobs;

public sealed class HangfireEmailQueue(IBackgroundJobClient jobs, IDataProtectionProvider protection) : IEmailQueue
{
    public string Enqueue(EmailMessage message)
    {
        var payload = protection.CreateProtector("Bds.EmailJob.v1").Protect(JsonSerializer.Serialize(message));
        return jobs.Enqueue<EmailJob>(job => job.SendAsync(payload, CancellationToken.None));
    }
}
