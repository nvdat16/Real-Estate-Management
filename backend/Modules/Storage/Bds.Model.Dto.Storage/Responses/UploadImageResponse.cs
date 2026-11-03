namespace Bds.Model.Dto.Storage.Responses;

public sealed record UploadImageResponse(string Key, string Url, string ContentType, long Length, string Sha256);
