using Bds.Model.Dto.RealEstate.Requests;

namespace Bds.Service.RealEstate.UseCases.Reports;

public interface IReportQuery
{
    ReportRequest Request { get; }
}
