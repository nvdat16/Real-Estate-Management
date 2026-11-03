using System.Text.Json;
using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Models;
using Bds.BuildingBlocks.Infrastructure.BackgroundJobs;
using Microsoft.AspNetCore.DataProtection;

namespace Bds.Tests.Unit.Email;

public sealed class EmailJobTests
{
    [Fact]
    public async Task Protected_payload_is_decrypted_for_delivery()
    {
        var protection = new EphemeralDataProtectionProvider();
        var sender = new RecordingSender();
        var message = new EmailMessage("customer@example.com", "Mời ký", "<p>OTP 123456</p>");
        var payload = protection.CreateProtector("Bds.EmailJob.v1").Protect(JsonSerializer.Serialize(message));

        Assert.DoesNotContain("123456", payload);
        await new EmailJob(sender, protection).SendAsync(payload, default);
        Assert.Equal(message, sender.Message);
    }

    [Fact]
    public async Task Smtp_failure_does_not_expose_email_or_otp_in_job_error()
    {
        var protection = new EphemeralDataProtectionProvider();
        var sender = new RecordingSender { Fail = true };
        var payload = protection.CreateProtector("Bds.EmailJob.v1")
            .Protect(JsonSerializer.Serialize(new EmailMessage("customer@example.com", "OTP", "123456")));
        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => new EmailJob(sender, protection).SendAsync(payload, default));
        Assert.DoesNotContain("123456", error.ToString());
        Assert.DoesNotContain("customer@example.com", error.ToString());
        Assert.Null(error.InnerException);
    }

    private sealed class RecordingSender : IEmailSender
    {
        public EmailMessage? Message { get; private set; }
        public bool Fail { get; init; }
        public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
        {
            if (Fail) throw new InvalidOperationException("SMTP customer@example.com OTP 123456");
            Message = message;
            return Task.CompletedTask;
        }
    }
}
