using Bds.Service.RealEstate.UseCases.Reports.Queries;
using FluentValidation;

namespace Bds.Service.RealEstate.UseCases.Reports.Validators;

public sealed class GetDashboardValidator : AbstractValidator<GetDashboardQuery>
{
    public GetDashboardValidator()
    {
        this.AddReportRules();
    }
}
