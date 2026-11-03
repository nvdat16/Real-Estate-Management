namespace Bds.BuildingBlocks.Application.Models;

public sealed record StoredFile(string Key, string ContentType, long Length, string Sha256);
