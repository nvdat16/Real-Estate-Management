namespace Bds.BuildingBlocks.Application.Models;

public sealed record PrivateDocument(Stream Content, string ContentType, string FileName, string? Sha256);
