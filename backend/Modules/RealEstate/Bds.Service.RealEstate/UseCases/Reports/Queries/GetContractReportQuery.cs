using Bds.BuildingBlocks.Application.Models;
using Bds.Model.Dto.RealEstate.Requests;
using Bds.Model.Dto.RealEstate.Responses;
using MediatR;

namespace Bds.Service.RealEstate.UseCases.Reports.Queries;

public sealed record GetContractReportQuery(ReportRequest Request, WorkflowActor Actor) : IRequest<PeriodReportResponse>, IReportQuery;
