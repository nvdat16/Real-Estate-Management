using MediatR;

namespace Bds.Service.Storage.UseCases.Images.Queries;

public sealed record GetImageQuery(string Key) : IRequest<(Stream Content, string ContentType)>;
