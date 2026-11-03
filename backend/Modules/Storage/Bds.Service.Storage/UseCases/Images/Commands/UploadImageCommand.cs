using Bds.Model.Dto.Storage.Responses;
using MediatR;

namespace Bds.Service.Storage.UseCases.Images.Commands;

public sealed record UploadImageCommand(Stream Content, long Length, string ContentType) : IRequest<UploadImageResponse>;
