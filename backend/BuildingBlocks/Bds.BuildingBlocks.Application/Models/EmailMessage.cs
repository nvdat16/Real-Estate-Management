namespace Bds.BuildingBlocks.Application.Models;

public sealed record EmailMessage(string To, string Subject, string HtmlBody);
