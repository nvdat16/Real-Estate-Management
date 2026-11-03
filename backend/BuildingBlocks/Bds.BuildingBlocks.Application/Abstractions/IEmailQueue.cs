using Bds.BuildingBlocks.Application.Models;

namespace Bds.BuildingBlocks.Application.Abstractions;

public interface IEmailQueue
{
    string Enqueue(EmailMessage message);
}
