using Bds.BuildingBlocks.Application.Models;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Imports.Queries;

public sealed record DownloadImportTemplateQuery(string Kind, string Format) : IRequest<PrivateDocument>;
