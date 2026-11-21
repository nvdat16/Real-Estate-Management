using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Imports.Commands;

public sealed record ImportPropertiesCommand(Stream Content, string FileName, long Length) : IRequest<ImportResultResponse>;
