using MailKit.Security;

namespace Bds.BuildingBlocks.Infrastructure.Email;

public sealed class SmtpOptions
{
    public string Host { get; set; } = "";
    public int Port { get; set; } = 25;
    public string From { get; set; } = "";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public SecureSocketOptions Security { get; set; } = SecureSocketOptions.StartTls;
}
